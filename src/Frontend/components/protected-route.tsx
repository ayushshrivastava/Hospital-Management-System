'use client';

import { useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuthStore } from '@/lib/store';

interface ProtectedRouteProps {
  children: React.ReactNode;
  requiredRoles?: string[];
}

export function ProtectedRoute({ children, requiredRoles }: ProtectedRouteProps) {
  const router = useRouter();
  const { isAuthenticated, user } = useAuthStore();

  useEffect(() => {
    if (!isAuthenticated) {
      router.push('/login');
      return;
    }

    if (requiredRoles && user && !requiredRoles.includes(user.role)) {
      router.push('/unauthorized');
    }
  }, [isAuthenticated, user, requiredRoles, router]);

  if (!isAuthenticated) {
    return <div>Loading...</div>;
  }

  if (requiredRoles && user && !requiredRoles.includes(user.role)) {
    return <div>Unauthorized</div>;
  }

  return <>{children}</>;
}

