import { useQuery } from '@tanstack/react-query'
import {
  Box,
  Card,
  CardContent,
  Grid,
  Typography,
  CircularProgress,
  Alert,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
} from '@mui/material'
import {
  People as PeopleIcon,
  CreditCard as CreditCardIcon,
  AttachMoney as MoneyIcon,
  PersonAdd as PersonAddIcon,
} from '@mui/icons-material'
import { BarChart } from '@mui/x-charts/BarChart'
import { LineChart } from '@mui/x-charts/LineChart'
import { dashboardApi } from '../api/dashboard'
import { useAuth } from '../contexts/AuthContext'
import { UserRole } from '../types'

interface StatCardProps {
  title: string
  value: string | number
  icon: React.ReactNode
  color: string
}

function StatCard({ title, value, icon, color }: StatCardProps) {
  return (
    <Card>
      <CardContent>
        <Box display="flex" justifyContent="space-between" alignItems="center">
          <Box>
            <Typography color="text.secondary" variant="body2" gutterBottom>
              {title}
            </Typography>
            <Typography variant="h4" fontWeight="bold">
              {value}
            </Typography>
          </Box>
          <Box
            sx={{
              bgcolor: color,
              borderRadius: 2,
              p: 1.5,
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
            }}
          >
            {icon}
          </Box>
        </Box>
      </CardContent>
    </Card>
  )
}

export function Dashboard() {
  const { user } = useAuth()
  const isAdmin = user?.role === UserRole.Admin

  const {
    data: dashboardData,
    isLoading,
    error,
  } = useQuery({
    queryKey: ['dashboard'],
    queryFn: dashboardApi.getDashboard,
    enabled: isAdmin,
  })

  if (!isAdmin) {
    return (
      <Box>
        <Typography variant="h4" gutterBottom>
          Welcome, {user?.firstName}!
        </Typography>
        <Card>
          <CardContent>
            <Typography variant="h6" gutterBottom>
              Your Dashboard
            </Typography>
            <Typography color="text.secondary">
              You are logged in as a regular user. Visit the Subscription page to manage your plan.
            </Typography>
          </CardContent>
        </Card>
      </Box>
    )
  }

  if (isLoading) {
    return (
      <Box display="flex" justifyContent="center" alignItems="center" minHeight="400px">
        <CircularProgress />
      </Box>
    )
  }

  if (error) {
    return (
      <Alert severity="error">
        Failed to load dashboard data. Please try again later.
      </Alert>
    )
  }

  const data = dashboardData!

  return (
    <Box>
      <Typography variant="h4" gutterBottom>
        Dashboard
      </Typography>

      <Grid container spacing={3} mb={4}>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="Total Users"
            value={data.totalUsers}
            icon={<PeopleIcon sx={{ color: 'white' }} />}
            color="primary.main"
          />
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="Active Subscriptions"
            value={data.activeSubscriptions}
            icon={<CreditCardIcon sx={{ color: 'white' }} />}
            color="success.main"
          />
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="Monthly Revenue"
            value={`$${data.monthlyRevenue.toFixed(2)}`}
            icon={<MoneyIcon sx={{ color: 'white' }} />}
            color="warning.main"
          />
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="New Users (Month)"
            value={data.newUsersThisMonth}
            icon={<PersonAddIcon sx={{ color: 'white' }} />}
            color="info.main"
          />
        </Grid>
      </Grid>

      <Grid container spacing={3} mb={4}>
        <Grid item xs={12} md={6}>
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Revenue Trend
              </Typography>
              <LineChart
                xAxis={[
                  {
                    data: data.revenueChart.map((_, i) => i),
                    scaleType: 'point',
                    valueFormatter: (value) => data.revenueChart[value]?.label || '',
                  },
                ]}
                series={[
                  {
                    data: data.revenueChart.map((d) => d.value),
                    area: true,
                    color: '#1976d2',
                  },
                ]}
                height={300}
              />
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} md={6}>
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                User Growth
              </Typography>
              <BarChart
                xAxis={[
                  {
                    data: data.userGrowthChart.map((d) => d.label),
                    scaleType: 'band',
                  },
                ]}
                series={[
                  {
                    data: data.userGrowthChart.map((d) => d.value),
                    color: '#9c27b0',
                  },
                ]}
                height={300}
              />
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Card>
        <CardContent>
          <Typography variant="h6" gutterBottom>
            Recent Activity
          </Typography>
          <TableContainer component={Paper} variant="outlined">
            <Table>
              <TableHead>
                <TableRow>
                  <TableCell>User</TableCell>
                  <TableCell>Action</TableCell>
                  <TableCell>Time</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {data.recentActivity.map((activity) => (
                  <TableRow key={activity.id}>
                    <TableCell>{activity.userName}</TableCell>
                    <TableCell>{activity.action}</TableCell>
                    <TableCell>
                      {new Date(activity.timestamp).toLocaleString()}
                    </TableCell>
                  </TableRow>
                ))}
                {data.recentActivity.length === 0 && (
                  <TableRow>
                    <TableCell colSpan={3} align="center">
                      No recent activity
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
          </TableContainer>
        </CardContent>
      </Card>
    </Box>
  )
}
