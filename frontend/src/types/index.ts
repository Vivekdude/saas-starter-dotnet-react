export enum UserRole {
  User = 0,
  Admin = 1,
}

export enum SubscriptionStatus {
  Active = 0,
  Cancelled = 1,
  Expired = 2,
  PastDue = 3,
  Trialing = 4,
}

export enum BillingCycle {
  Monthly = 0,
  Yearly = 1,
}

export interface User {
  id: string
  email: string
  firstName: string
  lastName: string
  fullName: string
  role: UserRole
  isActive: boolean
  createdAt: string
}

export interface AuthResponse {
  accessToken: string
  refreshToken: string
  expiresAt: string
  user: User
}

export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  email: string
  password: string
  firstName: string
  lastName: string
}

export interface SubscriptionPlan {
  id: string
  name: string
  description: string
  price: number
  billingCycle: BillingCycle
  features: string[]
}

export interface Subscription {
  id: string
  userId: string
  plan: SubscriptionPlan
  status: SubscriptionStatus
  startDate: string
  endDate?: string
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
  hasPreviousPage: boolean
  hasNextPage: boolean
}

export interface ChartDataPoint {
  label: string
  value: number
}

export interface RecentActivity {
  id: string
  action: string
  userName: string
  timestamp: string
}

export interface DashboardData {
  totalUsers: number
  activeSubscriptions: number
  monthlyRevenue: number
  newUsersThisMonth: number
  revenueChart: ChartDataPoint[]
  userGrowthChart: ChartDataPoint[]
  recentActivity: RecentActivity[]
}
