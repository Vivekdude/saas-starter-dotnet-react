import { apiClient } from './client'
import type { PagedResult, User } from '../types'

export interface UpdateUserRequest {
  firstName?: string
  lastName?: string
  role?: number
  isActive?: boolean
}

export interface ChangePasswordRequest {
  currentPassword: string
  newPassword: string
}

export const usersApi = {
  getUsers: async (page = 1, pageSize = 10, search?: string): Promise<PagedResult<User>> => {
    const params = new URLSearchParams({
      page: page.toString(),
      pageSize: pageSize.toString(),
    })
    if (search) {
      params.append('search', search)
    }
    const response = await apiClient.get<PagedResult<User>>(`/users?${params}`)
    return response.data
  },

  getUser: async (id: string): Promise<User> => {
    const response = await apiClient.get<User>(`/users/${id}`)
    return response.data
  },

  updateUser: async (id: string, data: UpdateUserRequest): Promise<User> => {
    const response = await apiClient.put<User>(`/users/${id}`, data)
    return response.data
  },

  deleteUser: async (id: string): Promise<void> => {
    await apiClient.delete(`/users/${id}`)
  },

  updateProfile: async (data: UpdateUserRequest): Promise<User> => {
    const response = await apiClient.put<User>('/users/profile', data)
    return response.data
  },

  changePassword: async (data: ChangePasswordRequest): Promise<void> => {
    await apiClient.post('/users/change-password', data)
  },
}
