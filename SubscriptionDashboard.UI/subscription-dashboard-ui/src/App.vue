<template>
  <v-app>
    <v-app-bar app color="primary" dark>
      <v-app-bar-nav-icon @click="drawer = !drawer"></v-app-bar-nav-icon>
      <v-toolbar-title>Subscription Dashboard</v-toolbar-title>
      <v-spacer></v-spacer>
      <v-btn icon @click="refreshData">
        <v-icon>mdi-refresh</v-icon>
      </v-btn>
    </v-app-bar>

    <v-navigation-drawer v-model="drawer" app temporary>
      <v-list nav>
        <v-list-item link @click="activeView = 'dashboard'">
          <v-list-item-icon>
            <v-icon>mdi-view-dashboard</v-icon>
          </v-list-item-icon>
          <v-list-item-content>
            <v-list-item-title>Dashboard</v-list-item-title>
          </v-list-item-content>
        </v-list-item>
        <v-list-item link @click="activeView = 'subscriptions'">
          <v-list-item-icon>
            <v-icon>mdi-account-multiple</v-icon>
          </v-list-item-icon>
          <v-list-item-content>
            <v-list-item-title>Subscriptions</v-list-item-title>
          </v-list-item-content>
        </v-list-item>
        <v-list-item link @click="openAddDialog">
          <v-list-item-icon>
            <v-icon>mdi-plus</v-icon>
          </v-list-item-icon>
          <v-list-item-content>
            <v-list-item-title>Add Subscription</v-list-item-title>
          </v-list-item-content>
        </v-list-item>
        <v-divider></v-divider>
        <v-list-item link @click="logout">
          <v-list-item-icon>
            <v-icon>mdi-logout</v-icon>
          </v-list-item-icon>
          <v-list-item-content>
            <v-list-item-title>Logout</v-list-item-title>
          </v-list-item-content>
        </v-list-item>
      </v-list>
    </v-navigation-drawer>

    <v-main>
      <v-container fluid>
        <!-- Notification Snackbar -->
        <v-snackbar v-model="snackbar" :color="snackbarColor" timeout="5000" top>
          {{ snackbarText }}
          <template v-slot:actions>
            <v-btn color="white" text @click="snackbar = false">Close</v-btn>
          </template>
        </v-snackbar>

        <!-- Login View -->
        <div v-if="!isLoggedIn">
          <v-row justify="center">
            <v-col cols="12" sm="8" md="6" lg="4">
              <v-card>
                <v-card-title class="text-h5 text-center">
                  <v-icon large left>mdi-account-circle</v-icon>
                  Login to Dashboard
                </v-card-title>
                <v-card-text>
                  <v-form ref="loginForm" v-model="validLogin">
                    <v-text-field
                      v-model="loginCredentials.username"
                      label="Username"
                      required
                      :rules="[v => !!v || 'Username is required']"
                      prepend-icon="mdi-account"
                    ></v-text-field>
                    <v-text-field
                      v-model="loginCredentials.password"
                      label="Password"
                      type="password"
                      required
                      :rules="[v => !!v || 'Password is required']"
                      prepend-icon="mdi-lock"
                    ></v-text-field>
                    <v-btn
                      color="primary"
                      block
                      @click="login"
                      :loading="loginLoading"
                      :disabled="!validLogin"
                    >
                      Login
                    </v-btn>
                  </v-form>
                  <div class="text-center mt-4">
                    <p>Don't have an account? 
                      <a @click="showRegister = true" class="text-primary">Register</a>
                    </p>
                  </div>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>
          
          <!-- Register Dialog -->
          <v-dialog v-model="showRegister" max-width="500px">
            <v-card>
              <v-card-title class="text-h5">
                <v-icon left>mdi-account-plus</v-icon>
                Register New Account
              </v-card-title>
              <v-card-text>
                <v-form ref="registerForm" v-model="validRegister">
                  <v-text-field
                    v-model="registerCredentials.username"
                    label="Username"
                    required
                    :rules="[v => !!v || 'Username is required']"
                  ></v-text-field>
                  <v-text-field
                    v-model="registerCredentials.email"
                    label="Email"
                    required
                    :rules="[v => !!v || 'Email is required', v => /.+@.+\..+/.test(v) || 'Email must be valid']"
                  ></v-text-field>
                  <v-text-field
                    v-model="registerCredentials.password"
                    label="Password"
                    type="password"
                    required
                    :rules="[v => !!v || 'Password is required', v => v.length >= 6 || 'Password must be at least 6 characters']"
                  ></v-text-field>
                  <v-text-field
                    v-model="registerCredentials.confirmPassword"
                    label="Confirm Password"
                    type="password"
                    required
                    :rules="[v => !!v || 'Password confirmation is required', v => v === registerCredentials.password || 'Passwords must match']"
                  ></v-text-field>
                </v-form>
              </v-card-text>
              <v-card-actions>
                <v-spacer></v-spacer>
                <v-btn color="blue darken-1" text @click="showRegister = false">Cancel</v-btn>
                <v-btn color="blue darken-1" text @click="register" :disabled="!validRegister">Register</v-btn>
              </v-card-actions>
            </v-card>
          </v-dialog>
        </div>

        <!-- Dashboard View -->
        <div v-if="isLoggedIn && activeView === 'dashboard'">
          <!-- Stats Cards -->
          <v-row>
            <v-col cols="12" md="3">
              <v-card>
                <v-card-text class="text-center">
                  <v-icon x-large color="blue">mdi-account-multiple</v-icon>
                  <p class="text-h4">{{ stats.totalSubscriptions }}</p>
                  <p class="text-subtitle-1">Total Subscriptions</p>
                </v-card-text>
              </v-card>
            </v-col>
            <v-col cols="12" md="3">
              <v-card>
                <v-card-text class="text-center">
                  <v-icon x-large color="green">mdi-check-circle</v-icon>
                  <p class="text-h4">{{ stats.activeSubscriptions }}</p>
                  <p class="text-subtitle-1">Active</p>
                </v-card-text>
              </v-card>
            </v-col>
            <v-col cols="12" md="3">
              <v-card>
                <v-card-text class="text-center">
                  <v-icon x-large color="red">mdi-alert-circle</v-icon>
                  <p class="text-h4">{{ stats.expiringSoon }}</p>
                  <p class="text-subtitle-1">Expiring Soon</p>
                </v-card-text>
              </v-card>
            </v-col>
            <v-col cols="12" md="3">
              <v-card>
                <v-card-text class="text-center">
                  <v-icon x-large color="orange">mdi-currency-usd</v-icon>
                  <p class="text-h4">${{ formatPrice(stats.totalMonthlyCost) }}</p>
                  <p class="text-subtitle-1">Monthly Cost</p>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>

          <!-- Charts -->
          <v-row>
            <v-col cols="12" md="6">
              <v-card>
                <v-card-title>Status Distribution</v-card-title>
                <v-card-text>
                  <canvas ref="statusChart" height="300"></canvas>
                </v-card-text>
              </v-card>
            </v-col>
            <v-col cols="12" md="6">
              <v-card>
                <v-card-title>Category Distribution</v-card-title>
                <v-card-text>
                  <canvas ref="categoryChart" height="300"></canvas>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>

          <!-- Expiring Soon Section -->
          <v-row>
            <v-col cols="12">
              <v-card>
                <v-card-title>
                  <v-icon left>mdi-clock-alert</v-icon>
                  Expiring Soon (Next 30 Days)
                </v-card-title>
                <v-card-text>
                  <v-data-table
                    :headers="expiringHeaders"
                    :items="expiringSubscriptions"
                    :loading="loading"
                    class="elevation-1"
                    :items-per-page="5"
                    item-value="id"
                  >
                    <template v-slot:item.price="{ item }">
                      ${{ formatPrice(item.price) }}
                    </template>
                    <template v-slot:item.startDate="{ item }">
                      {{ formatDate(item.startDate) }}
                    </template>
                    <template v-slot:item.endDate="{ item }">
                      {{ item.endDate ? formatDate(item.endDate) : '-' }}
                    </template>
                    <template v-slot:item.daysLeft="{ item }">
                      <v-chip :color="getDaysLeftColor(item)" dark>
                        {{ getDaysLeft(item) }} days
                      </v-chip>
                    </template>
                  </v-data-table>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>
        </div>

        <!-- Subscriptions View -->
        <div v-if="isLoggedIn && activeView === 'subscriptions'">
          <v-row>
            <v-col cols="12">
              <v-card>
                <v-card-title class="text-h5">
                  <v-icon left>mdi-account-multiple</v-icon>
                  Company Subscriptions
                </v-card-title>
                <v-card-text>
                  <v-data-table
                    :headers="headers"
                    :items="subscriptions"
                    :loading="loading"
                    class="elevation-1"
                    :items-per-page="10"
                    item-value="id"
                  >
                    <template v-slot:top>
                      <v-toolbar flat>
                        <v-toolbar-title>Subscriptions</v-toolbar-title>
                        <v-spacer></v-spacer>
                        <v-btn color="success" @click="exportToCSV" class="mr-2">
                          <v-icon left>mdi-file-export</v-icon>
                          Export CSV
                        </v-btn>
                        <v-btn color="info" @click="exportToJSON" class="mr-2">
                          <v-icon left>mdi-file-export</v-icon>
                          Export JSON
                        </v-btn>
                        <v-btn color="warning" @click="checkExpiringSubscriptions" class="mr-2">
                          <v-icon left>mdi-bell</v-icon>
                          Check Expiring
                        </v-btn>
                        <v-btn color="primary" @click="openAddDialog">
                          <v-icon left>mdi-plus</v-icon>
                          New Subscription
                        </v-btn>
                      </v-toolbar>
                    </template>
                    <template v-slot:item.actions="{ item }">
                      <v-icon small class="mr-2" @click="editItem(item)">
                        mdi-pencil
                      </v-icon>
                      <v-icon small @click="deleteItem(item)">
                        mdi-delete
                      </v-icon>
                    </template>
                    <template v-slot:item.price="{ item }">
                      ${{ formatPrice(item.price) }}
                    </template>
                    <template v-slot:item.startDate="{ item }">
                      {{ formatDate(item.startDate) }}
                    </template>
                    <template v-slot:item.endDate="{ item }">
                      {{ item.endDate ? formatDate(item.endDate) : '-' }}
                    </template>
                    <template v-slot:item.isActive="{ item }">
                      <v-chip :color="item.isActive ? 'green' : 'red'" dark>
                        {{ item.isActive ? 'Active' : 'Inactive' }}
                      </v-chip>
                    </template>
                  </v-data-table>
                </v-card-text>
              </v-card>
            </v-col>
          </v-row>
        </div>
      </v-container>
    </v-main>

    <!-- Add/Edit Subscription Dialog -->
    <v-dialog v-model="dialog" max-width="500px">
      <v-card>
        <v-card-title>
          <span class="text-h5">{{ formTitle }}</span>
        </v-card-title>
        <v-card-text>
          <v-form ref="form" v-model="valid">
            <v-text-field
              v-model="editedItem.companyName"
              label="Company Name"
              required
              :rules="[v => !!v || 'Company name is required']"
            ></v-text-field>
            <v-text-field
              v-model="editedItem.serviceName"
              label="Service Name"
              required
              :rules="[v => !!v || 'Service name is required']"
            ></v-text-field>
            <v-text-field
              v-model="editedItem.category"
              label="Category"
              required
              :rules="[v => !!v || 'Category is required']"
            ></v-text-field>
            <v-text-field
              v-model="editedItem.price"
              label="Price"
              type="number"
              prefix="$"
              required
              :rules="[v => !!v || 'Price is required']"
            ></v-text-field>
            <v-menu
              v-model="startDateMenu"
              :close-on-content-click="false"
              :nudge-right="40"
              transition="scale-transition"
              offset-y
              min-width="auto"
            >
              <template v-slot:activator="{ on, attrs }">
                <v-text-field
                  v-model="editedItem.startDate"
                  label="Start Date"
                  prepend-icon="mdi-calendar"
                  readonly
                  v-bind="attrs"
                  v-on="on"
                ></v-text-field>
              </template>
              <v-date-picker
                v-model="editedItem.startDate"
                @input="startDateMenu = false"
              ></v-date-picker>
            </v-menu>
            <v-menu
              v-model="endDateMenu"
              :close-on-content-click="false"
              :nudge-right="40"
              transition="scale-transition"
              offset-y
              min-width="auto"
            >
              <template v-slot:activator="{ on, attrs }">
                <v-text-field
                  v-model="editedItem.endDate"
                  label="End Date (optional)"
                  prepend-icon="mdi-calendar"
                  readonly
                  v-bind="attrs"
                  v-on="on"
                  clearable
                ></v-text-field>
              </template>
              <v-date-picker
                v-model="editedItem.endDate"
                @input="endDateMenu = false"
              ></v-date-picker>
            </v-menu>
            <v-checkbox
              v-model="editedItem.isActive"
              label="Active"
            ></v-checkbox>
          </v-form>
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="closeDialog">Cancel</v-btn>
          <v-btn color="blue darken-1" text @click="save">Save</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Delete Confirmation Dialog -->
    <v-dialog v-model="deleteDialog" max-width="500px">
      <v-card>
        <v-card-title class="text-h5">Are you sure you want to delete this subscription?</v-card-title>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="deleteDialog = false">Cancel</v-btn>
          <v-btn color="red darken-1" text @click="confirmDelete">Delete</v-btn>
          <v-spacer></v-spacer>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-app>
</template>

<script>
import { ref, onMounted, computed, watch, nextTick } from 'vue'
import { apiService } from './services/apiService'
import { statsService } from './services/statsService'
import { exportService } from './services/exportService'
import Chart from 'chart.js/auto'

export default {
  name: 'App',
  setup() {
    // Auth state
    const isLoggedIn = ref(false)
    const loginLoading = ref(false)
    const validLogin = ref(false)
    const validRegister = ref(false)
    const showRegister = ref(false)
    const loginCredentials = ref({ username: '', password: '' })
    const registerCredentials = ref({ username: '', email: '', password: '', confirmPassword: '' })
    
    // UI state
    const drawer = ref(false)
    const dialog = ref(false)
    const deleteDialog = ref(false)
    const valid = ref(false)
    const loading = ref(false)
    const startDateMenu = ref(false)
    const endDateMenu = ref(false)
    const activeView = ref('dashboard')
    const snackbar = ref(false)
    const snackbarText = ref('')
    const snackbarColor = ref('success')
    const statusChart = ref(null)
    const categoryChart = ref(null)
    
    // Data
    const headers = [
      { title: 'Company', key: 'companyName' },
      { title: 'Service', key: 'serviceName' },
      { title: 'Category', key: 'category' },
      { title: 'Price', key: 'price' },
      { title: 'Start Date', key: 'startDate' },
      { title: 'End Date', key: 'endDate' },
      { title: 'Status', key: 'isActive' },
      { title: 'Actions', key: 'actions', sortable: false }
    ]
    
    const expiringHeaders = [
      { title: 'Company', key: 'companyName' },
      { title: 'Service', key: 'serviceName' },
      { title: 'Category', key: 'category' },
      { title: 'Price', key: 'price' },
      { title: 'Start Date', key: 'startDate' },
      { title: 'End Date', key: 'endDate' },
      { title: 'Days Left', key: 'daysLeft' }
    ]
    
    const subscriptions = ref([])
    const expiringSubscriptions = ref([])
    const stats = ref({
      totalSubscriptions: 0,
      activeSubscriptions: 0,
      inactiveSubscriptions: 0,
      expiringSoon: 0,
      totalMonthlyCost: 0,
      categories: []
    })
    
    const editedIndex = ref(-1)
    const editedItem = ref({
      id: 0,
      companyName: '',
      serviceName: '',
      category: '',
      price: 0,
      startDate: new Date().toISOString().substr(0, 10),
      endDate: null,
      isActive: true
    })
    
    const defaultItem = {
      id: 0,
      companyName: '',
      serviceName: '',
      category: '',
      price: 0,
      startDate: new Date().toISOString().substr(0, 10),
      endDate: null,
      isActive: true
    }
    
    let statusChartInstance = null
    let categoryChartInstance = null
    
    // Format date for display
    const formatDate = (dateString) => {
      if (!dateString) return ''
      const date = new Date(dateString)
      return date.toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'short',
        day: 'numeric'
      })
    }
    
    // Format price for display
    const formatPrice = (price) => {
      const numPrice = Number(price)
      return isNaN(numPrice) ? '0.00' : numPrice.toFixed(2)
    }
    
    // Calculate days left until expiration
    const getDaysLeft = (item) => {
      if (!item.endDate) return 'N/A'
      const endDate = new Date(item.endDate)
      const today = new Date()
      const diffTime = endDate - today
      const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24))
      return diffDays
    }
    
    // Get color based on days left
    const getDaysLeftColor = (item) => {
      const daysLeft = getDaysLeft(item)
      if (daysLeft <= 0) return 'red'
      if (daysLeft <= 7) return 'orange'
      if (daysLeft <= 30) return 'yellow'
      return 'green'
    }
    
    // Show snackbar notification
    const showSnackbar = (text, color = 'success') => {
      snackbarText.value = text
      snackbarColor.value = color
      snackbar.value = true
    }
    
    // Auth functions
    const login = async () => {
      try {
        loginLoading.value = true
        // In a real implementation, you would call an actual login API
        // For now, we'll simulate a successful login
        await new Promise(resolve => setTimeout(resolve, 1000))
        isLoggedIn.value = true
        showSnackbar('Login successful')
      } catch (error) {
        console.error('Login error:', error)
        showSnackbar('Invalid username or password', 'error')
      } finally {
        loginLoading.value = false
      }
    }
    
    const register = async () => {
      try {
        // In a real implementation, you would call an actual register API
        // For now, we'll simulate a successful registration
        await new Promise(resolve => setTimeout(resolve, 1000))
        showSnackbar('Registration successful. Please login.')
        showRegister.value = false
      } catch (error) {
        console.error('Registration error:', error)
        showSnackbar('Registration failed', 'error')
      }
    }
    
    const logout = () => {
      isLoggedIn.value = false
      showSnackbar('Logged out successfully')
    }
    
    // Export functions
    const exportToCSV = async () => {
      try {
        await exportService.exportToCSV()
        showSnackbar('Exported to CSV successfully')
      } catch (error) {
        console.error('Export error:', error)
        showSnackbar('Export failed', 'error')
      }
    }
    
    const exportToJSON = async () => {
      try {
        await exportService.exportToJSON()
        showSnackbar('Exported to JSON successfully')
      } catch (error) {
        console.error('Export error:', error)
        showSnackbar('Export failed', 'error')
      }
    }
    
    // Fetch data from API
    const fetchData = async () => {
      try {
        loading.value = true
        const data = await apiService.getSubscriptions()
        subscriptions.value = data
        
        // Filter expiring subscriptions (next 30 days)
        const today = new Date()
        const next30Days = new Date()
        next30Days.setDate(today.getDate() + 30)
        
        expiringSubscriptions.value = data.filter(sub => {
          if (!sub.endDate || !sub.isActive) return false
          const endDate = new Date(sub.endDate)
          return endDate >= today && endDate <= next30Days
        })
      } catch (error) {
        console.error('Error fetching subscriptions:', error)
        showSnackbar('Error loading subscriptions', 'error')
      } finally {
        loading.value = false
      }
    }
    
    // Fetch stats from API
    const fetchStats = async () => {
      try {
        const data = await statsService.getStats()
        stats.value = data
        await nextTick()
        renderCharts()
      } catch (error) {
        console.error('Error fetching stats:', error)
        showSnackbar('Error loading statistics', 'error')
      }
    }
    
    // Render charts
    const renderCharts = () => {
      // Destroy existing charts if they exist
      if (statusChartInstance) {
        statusChartInstance.destroy()
      }
      if (categoryChartInstance) {
        categoryChartInstance.destroy()
      }
      
      // Status Chart
      if (statusChart.value) {
        const statusCtx = statusChart.value.getContext('2d')
        statusChartInstance = new Chart(statusCtx, {
          type: 'doughnut',
          data: {
            labels: ['Active', 'Inactive'],
            datasets: [{
              data: [stats.value.activeSubscriptions, stats.value.inactiveSubscriptions],
              backgroundColor: ['green', 'red']
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false
          }
        })
      }
      
      // Category Chart
      if (categoryChart.value) {
        const categoryCtx = categoryChart.value.getContext('2d')
        const categories = stats.value.categories.map(c => c.category)
        const counts = stats.value.categories.map(c => c.count)
        const colors = [
          '#FF6384', '#36A2EB', '#FFCE56', '#4BC0C0', 
          '#9966FF', '#FF9F40', '#FF6384', '#C9CBCF'
        ]
        
        categoryChartInstance = new Chart(categoryCtx, {
          type: 'pie',
          data: {
            labels: categories,
            datasets: [{
              data: counts,
              backgroundColor: colors.slice(0, categories.length)
            }]
          },
          options: {
            responsive: true,
            maintainAspectRatio: false
          }
        })
      }
    }
    
    const refreshData = () => {
      fetchData()
      fetchStats()
    }
    
    const openAddDialog = () => {
      editedIndex.value = -1
      editedItem.value = { ...defaultItem }
      dialog.value = true
    }
    
    const editItem = (item) => {
      editedIndex.value = subscriptions.value.indexOf(item)
      editedItem.value = { ...item }
      dialog.value = true
    }
    
    const deleteItem = (item) => {
      editedIndex.value = subscriptions.value.indexOf(item)
      deleteDialog.value = true
    }
    
    const confirmDelete = async () => {
      try {
        await apiService.deleteSubscription(subscriptions.value[editedIndex.value].id)
        subscriptions.value.splice(editedIndex.value, 1)
        deleteDialog.value = false
        showSnackbar('Subscription deleted successfully')
        refreshData()
      } catch (error) {
        console.error('Error deleting subscription:', error)
        showSnackbar('Error deleting subscription', 'error')
        deleteDialog.value = false
      }
    }
    
    const closeDialog = () => {
      dialog.value = false
    }
    
    const save = async () => {
      try {
        // Ensure price is a number
        editedItem.value.price = Number(editedItem.value.price) || 0
        
        if (editedIndex.value > -1) {
          // Update existing item
          const updatedItem = await apiService.updateSubscription(
            subscriptions.value[editedIndex.value].id,
            editedItem.value
          )
          Object.assign(subscriptions.value[editedIndex.value], updatedItem)
          showSnackbar('Subscription updated successfully')
        } else {
          // Add new item
          const newItem = await apiService.createSubscription(editedItem.value)
          subscriptions.value.push(newItem)
          showSnackbar('Subscription added successfully')
        }
        closeDialog()
        refreshData()
      } catch (error) {
        console.error('Error saving subscription:', error)
        showSnackbar('Error saving subscription', 'error')
      }
    }
    
    // Check for expiring subscriptions
    const checkExpiringSubscriptions = async () => {
      try {
        const result = await apiService.checkExpiringSubscriptions(30)
        
        if (result.count > 0) {
          showSnackbar(`Found ${result.count} subscription(s) expiring soon!`, 'warning')
          
          // In a real implementation, you would send notifications to actual phone numbers
          // For demo purposes, we'll just log them
          result.subscriptions.forEach(sub => {
            const endDate = new Date(sub.endDate)
            const daysUntilExpiry = Math.ceil((endDate.getTime() - new Date().getTime()) / (1000 * 3600 * 24))
            const message = `Reminder: Your subscription to ${sub.companyName} - ${sub.serviceName} ` +
                           `will expire in ${daysUntilExpiry} days on ${endDate.toLocaleDateString()}. ` +
                           `Please renew to avoid service interruption.`
            
            console.log('Expiring subscription:', sub)
            console.log('Notification message:', message)
            
            // Simulate sending WhatsApp notification
            // In real implementation: await whatsappService.sendNotification(userPhoneNumber, message)
            showSnackbar(`Notification ready for: ${sub.companyName} - ${sub.serviceName}`, 'info')
          })
        } else {
          showSnackbar('No subscriptions expiring soon')
        }
        refreshData()
      } catch (error) {
        console.error('Error checking expiring subscriptions:', error)
        showSnackbar('Error checking expiring subscriptions', 'error')
      }
    }
    
    const formTitle = computed(() => {
      return editedIndex.value === -1 ? 'New Subscription' : 'Edit Subscription'
    })
    
    // Watch for view changes to load appropriate data
    watch(activeView, (newView) => {
      if (newView === 'dashboard') {
        fetchStats()
      }
    })
    
    onMounted(() => {
      fetchData()
      if (activeView.value === 'dashboard') {
        fetchStats()
      }
    })
    
    return {
      // Auth
      isLoggedIn,
      loginLoading,
      validLogin,
      validRegister,
      showRegister,
      loginCredentials,
      registerCredentials,
      login,
      register,
      logout,
      
      // UI
      drawer,
      dialog,
      deleteDialog,
      valid,
      loading,
      startDateMenu,
      endDateMenu,
      activeView,
      snackbar,
      snackbarText,
      snackbarColor,
      statusChart,
      categoryChart,
      
      // Data
      headers,
      expiringHeaders,
      subscriptions,
      expiringSubscriptions,
      stats,
      editedIndex,
      editedItem,
      formTitle,
      
      // Methods
      refreshData,
      openAddDialog,
      editItem,
      deleteItem,
      confirmDelete,
      closeDialog,
      save,
      formatDate,
      formatPrice,
      showSnackbar,
      checkExpiringSubscriptions,
      getDaysLeft,
      getDaysLeftColor,
      exportToCSV,
      exportToJSON
    }
  }
}
</script>

<style>
/* Add any custom styles here */
</style>