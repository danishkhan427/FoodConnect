# Restaurant Approval Guide

## How to Approve or Reject Restaurants

### Step 1: Login as Admin
1. Open the application in your browser
2. Navigate to the Login page
3. Login with admin credentials:
   - **Email**: `admin@foodconnect.com`
   - **Password**: `Admin123!` (or the password set during database seeding)

### Step 2: Access Restaurant Approvals Page
1. After logging in as admin, you'll see the navigation menu
2. Click on **"Restaurant Approvals"** in the menu
3. This will take you to `/admin/restaurants`

### Step 3: View Pending Restaurants
- On the Restaurant Approvals page, you'll see a table of all **Pending** restaurant enrollments
- Each row shows:
  - Restaurant Name
  - Email
  - Owner Name
  - Status (shown as "Pending" with a yellow/warning chip)

### Step 4: Approve a Restaurant
1. Find the restaurant you want to approve in the "Pending Approvals" table
2. Click the **"Approve"** button (green button) next to the restaurant
3. The restaurant status will immediately change to "Approved"
4. The restaurant owner will receive a notification that their restaurant has been approved
5. The restaurant will now be able to login

### Step 5: Reject a Restaurant (Optional)
1. If you need to reject a restaurant enrollment:
2. Click the **"Reject"** button (red button) next to the restaurant
3. A confirmation dialog will appear
4. Confirm the rejection
5. The restaurant status will change to "Rejected"
6. The restaurant owner will receive a notification that their enrollment was rejected
7. Rejected restaurants **cannot login** until they are approved

### Step 6: View All Restaurants
- Below the pending approvals table, you'll see a table of **All Restaurants**
- This shows all restaurants with their current status:
  - **Pending** (yellow/warning chip)
  - **Approved** (green/success chip)
  - **Rejected** (red/error chip)

## Important Notes

### For Restaurant Owners:
- After registering, you **CANNOT login** until admin approves your restaurant
- When you try to login with a pending status, you'll see this message:
  > "Your restaurant enrollment is pending admin approval. Please wait for approval before logging in."
- Once approved, you can login normally and manage your dishes

### For Admins:
- You have full control over restaurant enrollments
- You can approve or reject restaurants at any time
- Approved restaurants can login and start managing their dishes
- Rejected restaurants cannot login and must contact admin

## API Endpoints Used

- `GET /api/restaurants/pending` - Get all pending restaurants (Admin only)
- `POST /api/restaurants/{id}/approve` - Approve a restaurant (Admin only)
- `POST /api/restaurants/{id}/reject` - Reject a restaurant (Admin only)
- `GET /api/restaurants` - Get all restaurants (shows all for admin, only approved for others)

## Troubleshooting

### Restaurant can still login even when pending?
- Make sure you've restarted the API Gateway after the latest changes
- Check that the restaurant status in the database is actually "Pending" (status = 1)
- Verify the login check is working by checking the API logs

### Can't see the "Restaurant Approvals" menu item?
- Make sure you're logged in as an Admin user
- Check that your user role is "Admin" in the database
- Refresh the page after logging in

### Approval button not working?
- Check browser console for errors
- Verify the API Gateway is running
- Make sure you're logged in as Admin (check the JWT token)

