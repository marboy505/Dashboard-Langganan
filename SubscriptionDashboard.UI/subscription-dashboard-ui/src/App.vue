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
import { ref, onMounted, computed } from 'vue'
import { apiService } from './services/apiService'

export default {
  name: 'App',
  setup() {
    const drawer = ref(false)
    const dialog = ref(false)
    const deleteDialog = ref(false)
    const valid = ref(false)
    const loading = ref(false)
    const startDateMenu = ref(false)
    const endDateMenu = ref(false)
    const activeView = ref('subscriptions')
    const snackbar = ref(false)
    const snackbarText = ref('')
    const snackbarColor = ref('success')
    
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
    
    const subscriptions = ref([])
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
    
    // Show snackbar notification
    const showSnackbar = (text, color = 'success') => {
      snackbarText.value = text
      snackbarColor.value = color
      snackbar.value = true
    }
    
    // Fetch data from API
    const fetchData = async () => {
      try {
        loading.value = true
        const data = await apiService.getSubscriptions()
        subscriptions.value = data
      } catch (error) {
        console.error('Error fetching subscriptions:', error)
        showSnackbar('Error loading subscriptions', 'error')
      } finally {
        loading.value = false
      }
    }
    
    const refreshData = () => {
      fetchData()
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
      } catch (error) {
        console.error('Error checking expiring subscriptions:', error)
        showSnackbar('Error checking expiring subscriptions', 'error')
      }
    }
    
    const formTitle = computed(() => {
      return editedIndex.value === -1 ? 'New Subscription' : 'Edit Subscription'
    })
    
    onMounted(() => {
      fetchData()
    })
    
    return {
      drawer,
      dialog,
      deleteDialog,
      valid,
      loading,
      startDateMenu,
      endDateMenu,
      activeView,
      headers,
      subscriptions,
      editedIndex,
      editedItem,
      formTitle,
      snackbar,
      snackbarText,
      snackbarColor,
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
      checkExpiringSubscriptions
    }
  }
}
</script>

<style>
/* Add any custom styles here */
</style>