import axios, { AxiosInstance, AxiosError } from 'axios';

interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
}

interface AuthResponse {
  success: boolean;
  message: string;
  user?: {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    role: string;
  };
  accessToken?: string;
  refreshToken?: string;
}

class ApiClient {
  private axiosInstance: AxiosInstance;
  private baseURL: string;

  constructor(baseURL: string = process.env.NEXT_PUBLIC_API_URL || 'https://localhost:5001') {
    this.baseURL = baseURL;
    this.axiosInstance = axios.create({
      baseURL,
      timeout: parseInt(process.env.NEXT_PUBLIC_API_TIMEOUT || '30000'),
      headers: {
        'Content-Type': 'application/json',
      },
    });

    // Request interceptor
    this.axiosInstance.interceptors.request.use(
      (config) => {
        const token = localStorage.getItem('accessToken');
        if (token) {
          config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
      },
      (error) => Promise.reject(error)
    );

    // Response interceptor
    this.axiosInstance.interceptors.response.use(
      (response) => response,
      async (error: AxiosError) => {
        const originalRequest = error.config as any;

        if (error.response?.status === 401 && !originalRequest._retry) {
          originalRequest._retry = true;
          const refreshToken = localStorage.getItem('refreshToken');

          if (refreshToken) {
            try {
              const response = await this.axiosInstance.post<AuthResponse>(
                '/api/auth/refresh-token',
                { refreshToken }
              );

              if (response.data.success && response.data.accessToken) {
                localStorage.setItem('accessToken', response.data.accessToken);
                originalRequest.headers.Authorization = `Bearer ${response.data.accessToken}`;
                return this.axiosInstance(originalRequest);
              }
            } catch (refreshError) {
              localStorage.removeItem('accessToken');
              localStorage.removeItem('refreshToken');
              window.location.href = '/login';
            }
          }
        }

        return Promise.reject(error);
      }
    );
  }

  // Auth endpoints
  async register(data: any): Promise<AuthResponse> {
    const response = await this.axiosInstance.post<AuthResponse>('/api/auth/register', data);
    return response.data;
  }

  async login(email: string, password: string): Promise<AuthResponse> {
    const response = await this.axiosInstance.post<AuthResponse>('/api/auth/login', {
      email,
      password,
    });
    return response.data;
  }

  async logout(): Promise<void> {
    await this.axiosInstance.post('/api/auth/logout');
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
  }

  // Appointment endpoints
  async createAppointment(doctorId: string, appointmentDateTime: string, reasonForVisit: string) {
    const response = await this.axiosInstance.post('/api/appointments', {
      doctorId,
      appointmentDateTime,
      reasonForVisit,
    });
    return response.data;
  }

  async getAppointment(id: string) {
    const response = await this.axiosInstance.get(`/api/appointments/${id}`);
    return response.data;
  }

  async getPatientAppointments(pageNumber = 1, pageSize = 10) {
    const response = await this.axiosInstance.get('/api/appointments/patient/list', {
      params: { pageNumber, pageSize },
    });
    return response.data;
  }

  async getDoctorAppointments(pageNumber = 1, pageSize = 10) {
    const response = await this.axiosInstance.get('/api/appointments/doctor/list', {
      params: { pageNumber, pageSize },
    });
    return response.data;
  }

  async updateAppointmentStatus(id: string, status: string) {
    const response = await this.axiosInstance.put(`/api/appointments/${id}/status`, {
      status,
    });
    return response.data;
  }

  async cancelAppointment(id: string) {
    await this.axiosInstance.delete(`/api/appointments/${id}`);
  }
}

export const apiClient = new ApiClient();
export type { ApiResponse, AuthResponse };

