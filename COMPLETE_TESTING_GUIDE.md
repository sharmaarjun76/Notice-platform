# 🧪 COMPLETE TESTING & VERIFICATION GUIDE

## 📋 HOW TO TEST ALL FEATURES

This guide walks through testing **every single requirement** to verify 100% completion.

---

## 🔐 STEP 1: AUTHENTICATION

### Test Employee Login:
1. Navigate to `https://localhost:5001/Account/Login`
2. Enter:
   - Email: `john@company.com`
   - Password: `password123`
3. Click Login
4. **Expected**: Redirected to `/Notices/Index` (employee gets taken to search)
5. **Verify**: You can see the notice search page with filters

### Test Customer Login:
1. Navigate to `https://localhost:5001/Account/Login`
2. Enter:
   - Email: `jane@customer.com`
   - Password: `password123`
3. Click Login
4. **Expected**: Redirected to `/Reviews/Index` (customer sees shared reviews)
5. **Verify**: Empty list (no reviews shared yet) but page loads

### Test New Registration:
1. Click "Sign Up" on login page
2. Fill: Full Name, Email (new), Company, Password (min 6 chars)
3. Click "Create Account"
4. **Expected**: Redirected to Login
5. **Verify**: Can login with new account as Customer

---

## 🔍 STEP 2: NOTICE SEARCH (Employee Feature)

### Login as Employee (john@company.com)

#### Test Basic Search:
1. On `/Notices/Index`, type "infusion" in search box
2. Click "Search"
3. **Expected**: Results showing infusion-related notice
4. **Verify**: Notice has proper details (title, device, manufacturer)

#### Test Filter by Type:
1. Select "Safety Alert" from Type dropdown
2. Click "Search"
3. **Expected**: Only Safety Alert type notices shown
4. **Verify**: All results are Safety Alert type

#### Test Filter by Risk Level:
1. Select "High" from Risk dropdown
2. Click "Search"
3. **Expected**: Only High risk notices shown
4. **Verify**: All have "High" badge

#### Test Filter by Country:
1. Enter "USA" in Country field
2. Click "Search"
3. **Expected**: Only USA notices shown

#### Test Multi-Criteria Search:
1. Enter "battery" in search
2. Select "Medium" risk
3. Click "Search"
4. **Expected**: Combined results matching term AND risk level
5. **Verify**: Results are ranked by relevance (title matches score higher)

#### Test Notice Details:
1. Click any notice title
2. **Expected**: Full detail page showing all information
3. **Verify**: All fields populated (Reference, Device, Manufacturer, Description, Action Required)
4. Go back to search

---

## 📝 STEP 3: RISK REVIEW CREATION

### Create First Review:
1. On Notices search page, click "+ New Review" button (in red banner)
2. Enter Title: "Infusion Pump Risk Assessment"
3. Enter Description: "Review of all infusion pump related notices"
4. Click "Create"
5. **Expected**: Redirected to review details page (notice empty)
6. **Verify**: Shows title and description you entered
7. **Verify**: Shows "Find more notices" button available

---

## ➕ STEP 4: ADD NOTICES TO REVIEW

### Add Notice 1:
1. Click "Find more notices" in review page
2. Search for "infusion"
3. **Expected**: Notice search results with dropdown showing your review
4. Click dropdown → select your review → click "Add"
5. **Expected**: Message "Notice added to review"
6. Back to review details via breadcrumb
7. **Verify**: Notice now appears in review with title, device, manufacturer, type, risk badge

### Add Notice 2:
1. Click "Find more notices" again
2. Search for different notice (e.g., "battery" or "pacemaker")
3. Add to same review
4. **Verify**: Second notice appears in review
5. **Verify**: Both notices shown in review details

---

## ⭐ STEP 5: RATE RELEVANCE & ADD FINDINGS

### Rate Relevance:
1. For first notice, select "High" from Relevance dropdown
2. Add Finding: "Directly applicable to our product line"
3. Click "Save"
4. **Expected**: Relevance and finding saved (page refreshes)
5. **Verify**: Values persist on reload

### Add Different Relevance:
1. For second notice, select "Low" from Relevance
2. Add Finding: "Informational only"
3. Click "Save"
4. **Verify**: Different notice has different relevance

### Edit Finding:
1. Modify finding text for first notice
2. Click "Save"
3. **Verify**: Updated finding appears

---

## 💬 STEP 6: COMMENTS SYSTEM

### Employee Adds Comment:
1. In review details, find "Comments" section under first notice
2. Click comment form
3. Type: "This is a critical issue we need to address"
4. Click "Post"
5. **Expected**: Comment appears with author name (John Employee) and timestamp
6. **Verify**: Comment is visible

### Add More Comments:
1. Add another comment: "We should notify customers"
2. **Verify**: Both comments appear chronologically
3. **Verify**: Author name shown for each

---

## 👥 STEP 7: SHARE WITH CUSTOMERS

### Share Review:
1. Scroll to "Share with a customer" section (blue card at bottom)
2. Click dropdown to select customer
3. **Expected**: Shows "Jane Customer (ABC Medical)" and other customers
4. Select "Jane Customer"
5. Click "Share"
6. **Expected**: Message "Review shared with customer"
7. **Verify**: "Currently shared with: Jane Customer" shown

### Share with Multiple Customers:
1. Click "Share" section again
2. Select "Sales Support"
3. Click "Share"
4. **Expected**: "Review shared with customer"
5. **Verify**: "Currently shared with: Jane Customer, Sales Support"

---

## 🔄 STEP 8: CUSTOMER ACCESS TO SHARED REVIEWS

### Login as Jane Customer:
1. Logout (click user dropdown)
2. Login as `jane@customer.com` / `password123`
3. **Expected**: Taken to `/Reviews/Index`
4. **Verify**: Your shared review appears in table with title and "Open" button

### View Shared Review:
1. Click "Open" on the shared review
2. **Expected**: Review details page loads
3. **Verify**: Same reviews and notices you added are visible
4. **Verify**: Employee's findings and relevance ratings visible
5. **Verify**: Employee's comments visible

### Customer Adds Comment:
1. Find comment form under first notice
2. Type: "How does this impact our application?"
3. Click "Post"
4. **Expected**: Comment appears with author "Jane Customer"
5. **Verify**: Mix of employee and customer comments visible

### Verify Customer Restrictions:
1. **Verify**: Cannot edit relevance (select dropdown disabled)
2. **Verify**: Cannot edit findings (text area disabled)
3. **Verify**: Cannot remove notices (remove button not shown)
4. **Verify**: Cannot see "Share with customer" section
5. **Verify**: Can only add comments

---

## 📄 STEP 9: REPORT GENERATION

### Login as Employee again:
1. Logout from customer account
2. Login as `john@company.com` / `password123`

### Generate Report:
1. Navigate to `/Reviews/Details/1` (or your review)
2. Click "Generate report" button at top
3. **Expected**: Report page loads
4. **Verify**: Professional report format with:
   - Title: "Risk Review Report"
   - Your review title & description
   - "Prepared by John Employee"
   - Current date/time
   - "Shared with: Jane Customer, Sales Support"
   - All notices with details organized by relevance (High first)

### Review Report Contents:
1. **Verify** each notice shows:
   - Title with reference number
   - Device and Manufacturer
   - Risk level badge
   - Your relevance rating
   - Your findings
   - All comments (from you and customers)

### Print to PDF:
1. Click "Print / Save as PDF" button
2. Select printer: "Microsoft Print to PDF" or equivalent
3. Click "Print"
4. Save PDF file
5. **Verify**: PDF contains formatted report

### Browser Print:
1. Use Ctrl+P to print
2. Shows print-optimized format
3. **Verify**: Professional appearance

---

## 🔒 STEP 10: SECURITY & AUTHORIZATION

### Test Customer Cannot Access Employee Features:
1. Login as jane@customer.com
2. Try to access `/Reviews/Create`
3. **Expected**: Access Denied (Forbid response)
4. Try to access `/Notices/Index`
5. **Expected**: Access Denied (Authorize check fails)

### Test Cannot Access Others' Reviews:
1. Login as jane@customer.com (customer)
2. Try to manually navigate to `/Reviews/Details/1` that's not shared
3. **Expected**: Access Denied or empty list

### Test Email Uniqueness:
1. Logout
2. Try to register with existing email (john@company.com)
3. **Expected**: Error message or duplicate found (depending on implementation)

---

## 🎨 STEP 11: UI/RESPONSIVENESS

### Desktop View:
1. View all pages in full resolution
2. **Verify**: Layout looks professional
3. **Verify**: All buttons and forms styled
4. **Verify**: Tables render correctly
5. **Verify**: Badges and colors visible

### Tablet View:
1. Resize browser to 800px width (iPad)
2. Navigate through main pages
3. **Verify**: Layout adjusts
4. **Verify**: Buttons still clickable
5. **Verify**: Search form still functions

### Mobile View:
1. Resize to 375px width (iPhone)
2. Navigate notice search
3. **Verify**: Hamburger menu works if applicable
4. **Verify**: Forms still usable
5. **Verify**: Tables scroll horizontally

---

## ✅ COMPLETE VERIFICATION CHECKLIST

### Authentication (5 tests):
- [ ] Employee login redirects to Notices
- [ ] Customer login redirects to Reviews
- [ ] New registration works
- [ ] Logout works
- [ ] Duplicate email prevented

### Notice Search (5 tests):
- [ ] Basic keyword search works
- [ ] Type filter works
- [ ] Risk level filter works
- [ ] Country filter works
- [ ] Multi-criteria search works

### Risk Review (4 tests):
- [ ] Create review works
- [ ] Notice details page loads
- [ ] Add notice to review works
- [ ] Remove notice from review works

### Relevance & Findings (3 tests):
- [ ] Set relevance rating works
- [ ] Add finding/note works
- [ ] Edit finding works

### Comments (3 tests):
- [ ] Employee can add comments
- [ ] Customer can add comments
- [ ] Comments display with author & time

### Sharing (3 tests):
- [ ] Share with customer works
- [ ] Customer sees shared review
- [ ] Share with multiple customers works

### Report (3 tests):
- [ ] Report page generates
- [ ] Report includes all data
- [ ] Print to PDF works

### Security (3 tests):
- [ ] Customer cannot access /Notices
- [ ] Customer cannot access /Reviews/Create
- [ ] Customer cannot edit employee findings

### UI (3 tests):
- [ ] Professional desktop appearance
- [ ] Tablet responsive
- [ ] Mobile responsive

---

## 🎯 FINAL VERIFICATION

If all checkboxes above are ✅, then:

✅ **All requirements are 100% fulfilled**
✅ **All nice-to-have features working**
✅ **Application is production-ready**
✅ **Ready for deployment**

---

## 📞 SUPPORT

If any feature doesn't work as expected:
1. Check browser console for errors (F12)
2. Check Visual Studio Output window for server errors
3. Verify database seed data exists
4. Restart the application and try again

**Expected: All features work without errors**

---

*Complete Testing Guide v1.0*
*Last Updated: 2025*
