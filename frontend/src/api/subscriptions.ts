import { apiClient } from './client'
import type { Subscription, SubscriptionPlan } from '../types'

export const subscriptionsApi = {
  getPlans: async (): Promise<SubscriptionPlan[]> => {
    const response = await apiClient.get<SubscriptionPlan[]>('/subscriptions/plans')
    return response.data
  },

  getCurrentSubscription: async (): Promise<Subscription | null> => {
    try {
      const response = await apiClient.get<Subscription>('/subscriptions/current')
      return response.data
    } catch {
      return null
    }
  },

  getSubscriptionHistory: async (): Promise<Subscription[]> => {
    const response = await apiClient.get<Subscription[]>('/subscriptions/history')
    return response.data
  },

  subscribe: async (planId: string): Promise<Subscription> => {
    const response = await apiClient.post<Subscription>('/subscriptions/subscribe', { planId })
    return response.data
  },

  cancelSubscription: async (): Promise<void> => {
    await apiClient.post('/subscriptions/cancel')
  },
}
