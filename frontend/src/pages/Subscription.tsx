import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import {
  Box,
  Card,
  CardContent,
  Typography,
  Grid,
  Button,
  Chip,
  List,
  ListItem,
  ListItemIcon,
  ListItemText,
  CircularProgress,
  Alert,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
} from '@mui/material'
import { Check as CheckIcon } from '@mui/icons-material'
import { useState } from 'react'
import { subscriptionsApi } from '../api/subscriptions'
import { BillingCycle, SubscriptionStatus, type SubscriptionPlan } from '../types'

export function Subscription() {
  const queryClient = useQueryClient()
  const [selectedPlan, setSelectedPlan] = useState<SubscriptionPlan | null>(null)
  const [showCancelDialog, setShowCancelDialog] = useState(false)

  const { data: plans, isLoading: plansLoading } = useQuery({
    queryKey: ['subscription-plans'],
    queryFn: subscriptionsApi.getPlans,
  })

  const { data: currentSubscription, isLoading: subscriptionLoading } = useQuery({
    queryKey: ['current-subscription'],
    queryFn: subscriptionsApi.getCurrentSubscription,
  })

  const subscribeMutation = useMutation({
    mutationFn: (planId: string) => subscriptionsApi.subscribe(planId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['current-subscription'] })
      setSelectedPlan(null)
    },
  })

  const cancelMutation = useMutation({
    mutationFn: subscriptionsApi.cancelSubscription,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['current-subscription'] })
      setShowCancelDialog(false)
    },
  })

  const handleSubscribe = () => {
    if (selectedPlan) {
      subscribeMutation.mutate(selectedPlan.id)
    }
  }

  const handleCancel = () => {
    cancelMutation.mutate()
  }

  if (plansLoading || subscriptionLoading) {
    return (
      <Box display="flex" justifyContent="center" alignItems="center" minHeight="400px">
        <CircularProgress />
      </Box>
    )
  }

  return (
    <Box>
      <Typography variant="h4" gutterBottom>
        Subscription Plans
      </Typography>

      {currentSubscription && (
        <Alert
          severity="info"
          sx={{ mb: 4 }}
          action={
            currentSubscription.status === SubscriptionStatus.Active && (
              <Button color="inherit" size="small" onClick={() => setShowCancelDialog(true)}>
                Cancel
              </Button>
            )
          }
        >
          <Typography variant="subtitle2">
            Current Plan: <strong>{currentSubscription.plan.name}</strong>
          </Typography>
          <Typography variant="body2">
            Status: {SubscriptionStatus[currentSubscription.status]} |
            {currentSubscription.endDate && ` Expires: ${new Date(currentSubscription.endDate).toLocaleDateString()}`}
          </Typography>
        </Alert>
      )}

      <Grid container spacing={3}>
        {plans?.map((plan) => {
          const isCurrentPlan = currentSubscription?.plan.id === plan.id
          return (
            <Grid item xs={12} md={4} key={plan.id}>
              <Card
                sx={{
                  height: '100%',
                  display: 'flex',
                  flexDirection: 'column',
                  border: isCurrentPlan ? 2 : 1,
                  borderColor: isCurrentPlan ? 'primary.main' : 'divider',
                }}
              >
                <CardContent sx={{ flexGrow: 1 }}>
                  <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
                    <Typography variant="h5" fontWeight="bold">
                      {plan.name}
                    </Typography>
                    {isCurrentPlan && (
                      <Chip label="Current" color="primary" size="small" />
                    )}
                  </Box>
                  <Typography variant="h3" fontWeight="bold" mb={1}>
                    ${plan.price}
                    <Typography component="span" variant="body1" color="text.secondary">
                      /{plan.billingCycle === BillingCycle.Monthly ? 'mo' : 'yr'}
                    </Typography>
                  </Typography>
                  <Typography color="text.secondary" mb={3}>
                    {plan.description}
                  </Typography>
                  <List dense>
                    {plan.features.map((feature, index) => (
                      <ListItem key={index} disableGutters>
                        <ListItemIcon sx={{ minWidth: 36 }}>
                          <CheckIcon color="success" fontSize="small" />
                        </ListItemIcon>
                        <ListItemText primary={feature} />
                      </ListItem>
                    ))}
                  </List>
                </CardContent>
                <Box p={2} pt={0}>
                  <Button
                    fullWidth
                    variant={isCurrentPlan ? 'outlined' : 'contained'}
                    disabled={isCurrentPlan}
                    onClick={() => setSelectedPlan(plan)}
                  >
                    {isCurrentPlan ? 'Current Plan' : 'Select Plan'}
                  </Button>
                </Box>
              </Card>
            </Grid>
          )
        })}
      </Grid>

      {/* Subscribe Dialog */}
      <Dialog open={!!selectedPlan} onClose={() => setSelectedPlan(null)}>
        <DialogTitle>Confirm Subscription</DialogTitle>
        <DialogContent>
          <Typography>
            You are about to subscribe to the <strong>{selectedPlan?.name}</strong> plan
            for <strong>${selectedPlan?.price}/{selectedPlan?.billingCycle === BillingCycle.Monthly ? 'month' : 'year'}</strong>.
          </Typography>
          {currentSubscription && (
            <Alert severity="warning" sx={{ mt: 2 }}>
              Your current subscription will be cancelled and replaced with the new plan.
            </Alert>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setSelectedPlan(null)}>Cancel</Button>
          <Button
            variant="contained"
            onClick={handleSubscribe}
            disabled={subscribeMutation.isPending}
          >
            {subscribeMutation.isPending ? 'Processing...' : 'Confirm'}
          </Button>
        </DialogActions>
      </Dialog>

      {/* Cancel Dialog */}
      <Dialog open={showCancelDialog} onClose={() => setShowCancelDialog(false)}>
        <DialogTitle>Cancel Subscription</DialogTitle>
        <DialogContent>
          <Typography>
            Are you sure you want to cancel your subscription? You will continue to have access
            until the end of your current billing period.
          </Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setShowCancelDialog(false)}>Keep Subscription</Button>
          <Button
            variant="contained"
            color="error"
            onClick={handleCancel}
            disabled={cancelMutation.isPending}
          >
            {cancelMutation.isPending ? 'Cancelling...' : 'Cancel Subscription'}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  )
}
