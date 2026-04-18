# Email Service Setup Guide

## Overview

The FoodConnect application now includes email functionality for:
1. **Email Validation**: Validates email addresses during registration (checks for valid email domains like Gmail, Yahoo, Outlook, etc.)
2. **Review Notifications**: Sends email notifications to restaurant owners when customers submit reviews

## Email Configuration

### Step 1: Configure Email Settings in appsettings.json

Open `src/FoodConnect.API.Gateway/appsettings.json` and update the Email section:

```json
{
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": "587",
    "SmtpUsername": "your-email@gmail.com",
    "SmtpPassword": "your-app-password",
    "FromEmail": "noreply@foodconnect.com",
    "FromName": "FoodConnect"
  }
}
```

### Step 2: Gmail Setup (Recommended)

If using Gmail:

1. **Enable 2-Factor Authentication** on your Google account
2. **Generate an App Password**:
   - Go to: https://myaccount.google.com/apppasswords
   - Select "Mail" and "Other (Custom name)"
   - Enter "FoodConnect" as the name
   - Copy the generated 16-character password
3. **Update appsettings.json**:
   - `SmtpUsername`: Your Gmail address (e.g., `yourname@gmail.com`)
   - `SmtpPassword`: The 16-character app password (not your regular password)

### Step 3: Other Email Providers

#### Outlook/Hotmail:
```json
{
  "Email": {
    "SmtpServer": "smtp-mail.outlook.com",
    "SmtpPort": "587",
    "SmtpUsername": "your-email@outlook.com",
    "SmtpPassword": "your-password"
  }
}
```

#### Yahoo:
```json
{
  "Email": {
    "SmtpServer": "smtp.mail.yahoo.com",
    "SmtpPort": "587",
    "SmtpUsername": "your-email@yahoo.com",
    "SmtpPassword": "your-app-password"
  }
}
```

#### Custom SMTP Server:
```json
{
  "Email": {
    "SmtpServer": "smtp.yourdomain.com",
    "SmtpPort": "587",
    "SmtpUsername": "noreply@yourdomain.com",
    "SmtpPassword": "your-password"
  }
}
```

## Features

### 1. Email Validation During Registration

When a user registers:
- ✅ Email format is validated
- ✅ Email domain is checked (must be a valid domain like gmail.com, yahoo.com, etc.)
- ✅ Email must not already exist in the database

**Supported Email Domains:**
- Gmail (gmail.com)
- Yahoo (yahoo.com)
- Outlook (outlook.com)
- Hotmail (hotmail.com)
- iCloud (icloud.com)
- ProtonMail (protonmail.com)
- Any domain with valid format (e.g., company.com)

### 2. Review Notification Emails

When a customer submits a review:
- ✅ Restaurant owner receives an email notification
- ✅ Email includes:
  - Customer name
  - Dish name
  - Rating (stars)
  - Review comment (if provided)
  - Date and time of review

**Email Template:**
```
Subject: New Review Received - [Dish Name]

Hello [Restaurant Owner Name],

A customer has left a review for your dish [Dish Name] at [Restaurant Name].

Rating: ⭐⭐⭐⭐⭐ (5/5)
Customer: [Customer Name]
Comment: [Review Comment]
Date: January 15, 2024 at 02:30 PM UTC
```

## Development Mode

If email credentials are not configured:
- ✅ Email validation still works (checks format and domain)
- ✅ Review creation still works
- ✅ Email sending is skipped (logged instead)
- ✅ Application continues to function normally

This allows development without email setup.

## Testing

### Test Email Validation:
1. Try registering with invalid email: `invalid-email` → Should fail
2. Try registering with valid email: `test@gmail.com` → Should succeed
3. Try registering with duplicate email → Should fail

### Test Review Email:
1. Place an order as a customer
2. Submit a review after order completion
3. Check restaurant owner's email inbox
4. Verify email contains review details

## Troubleshooting

### Emails Not Sending:
1. **Check appsettings.json**: Ensure email credentials are correct
2. **Check Gmail App Password**: Make sure you're using an app password, not your regular password
3. **Check Firewall**: Ensure port 587 is not blocked
4. **Check Logs**: Look for email-related errors in API Gateway logs

### Email Validation Failing:
1. **Check Email Format**: Must be `user@domain.com`
2. **Check Domain**: Must be a recognized email provider or valid domain
3. **Check Logs**: Look for validation errors

### Gmail "Less Secure App" Error:
- Gmail no longer supports "less secure apps"
- **Solution**: Use App Passwords (see Step 2 above)

## Security Notes

⚠️ **Important**: 
- Never commit email passwords to version control
- Use environment variables or Azure Key Vault in production
- Use App Passwords instead of regular passwords
- Consider using SendGrid, Mailgun, or AWS SES for production

## Production Recommendations

For production, consider:
1. **Email Service Providers**:
   - SendGrid (free tier: 100 emails/day)
   - Mailgun (free tier: 5,000 emails/month)
   - AWS SES (very affordable)
   - Azure Communication Services

2. **Configuration**:
   - Store credentials in environment variables
   - Use Azure Key Vault or AWS Secrets Manager
   - Enable email delivery tracking
   - Set up bounce handling

