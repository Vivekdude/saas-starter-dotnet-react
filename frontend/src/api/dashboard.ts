import { apiClient } from './client'
import type { DashboardData } from '../types'

export const dashboardApi = {
  getDashboard: async (): Promise<DashboardData> => {
    const response = await apiClient.get<DashboardData>('/dashboard')
    return response.data
  },

  getQuickStats: async (): Promise<{
    totalUsers: number
    activeSubscriptions: number
    planDistribution: Array<{ plan: string; count: number }>
  }> => {
    const response = await apiClient.get('/dashboard/stats')
    return response.data
  },
}
