# Design Ontology

## Design System Overview
**Framework:** Angular
**Styling Approach:** Component-based with CSS/SCSS
**Design Philosophy:** Clean, modern, user-centric

---

## Design Tokens

### Colors
**Primary Colors:**
- Primary: #007bff (Blue)
- Primary Dark: #0056b3
- Primary Light: #66b0ff

**Secondary Colors:**
- Secondary: #6c757d (Gray)
- Secondary Dark: #495057
- Secondary Light: #adb5bd

**Status Colors:**
- Success: #28a745 (Green)
- Warning: #ffc107 (Yellow)
- Error: #dc3545 (Red)
- Info: #17a2b8 (Cyan)

**Neutral Colors:**
- White: #ffffff
- Black: #000000
- Gray 100: #f8f9fa
- Gray 200: #e9ecef
- Gray 300: #dee2e6
- Gray 400: #ced4da
- Gray 500: #adb5bd
- Gray 600: #6c757d
- Gray 700: #495057
- Gray 800: #343a40
- Gray 900: #212529

---

### Typography
**Font Family:**
- Primary: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif
- Monospace: "SF Mono", Monaco, Consolas, "Liberation Mono", "Courier New", monospace

**Font Sizes:**
- xs: 0.75rem (12px)
- sm: 0.875rem (14px)
- base: 1rem (16px)
- lg: 1.125rem (18px)
- xl: 1.25rem (20px)
- 2xl: 1.5rem (24px)
- 3xl: 1.875rem (30px)
- 4xl: 2.25rem (36px)

**Font Weights:**
- light: 300
- normal: 400
- medium: 500
- semibold: 600
- bold: 700

**Line Heights:**
- tight: 1.25
- normal: 1.5
- relaxed: 1.75

---

### Spacing
**Scale:**
- 0: 0
- 1: 0.25rem (4px)
- 2: 0.5rem (8px)
- 3: 0.75rem (12px)
- 4: 1rem (16px)
- 5: 1.25rem (20px)
- 6: 1.5rem (24px)
- 8: 2rem (32px)
- 10: 2.5rem (40px)
- 12: 3rem (48px)
- 16: 4rem (64px)
- 20: 5rem (80px)

---

### Border Radius
- none: 0
- sm: 0.125rem (2px)
- base: 0.25rem (4px)
- md: 0.375rem (6px)
- lg: 0.5rem (8px)
- xl: 0.75rem (12px)
- 2xl: 1rem (16px)
- full: 9999px

---

### Shadows
- sm: 0 1px 2px 0 rgba(0, 0, 0, 0.05)
- base: 0 1px 3px 0 rgba(0, 0, 0, 0.1), 0 1px 2px 0 rgba(0, 0, 0, 0.06)
- md: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06)
- lg: 0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -2px rgba(0, 0, 0, 0.05)
- xl: 0 20px 25px -5px rgba(0, 0, 0, 0.1), 0 10px 10px -5px rgba(0, 0, 0, 0.04)

---

### Breakpoints
**Responsive Design:**
- sm: 640px
- md: 768px
- lg: 1024px
- xl: 1280px
- 2xl: 1536px

---

## Component Hierarchy

### Atoms (Basic UI Elements)
- Button
- Input
- Label
- Text
- Icon
- Checkbox
- Radio
- Select
- Link
- Badge
- Spinner

### Molecules (Combinations of Atoms)
- Form Field (Label + Input + Error Message)
- Button Group
- Card Header
- Alert Message
- Form Validation
- Password Strength Indicator

### Organisms (Complex UI Sections)
- Registration Form
- Login Form
- Navigation Bar
- Sidebar
- Modal
- Form Container
- Success/Error Toast

### Templates (Page Layouts)
- Registration Page
- Login Page
- Dashboard Layout
- Auth Layout

---

## Component Specifications

### Button
**Variants:**
- Primary (filled, primary color)
- Secondary (filled, secondary color)
- Outline (bordered)
- Ghost (transparent with hover)
- Danger (error color)

**Sizes:**
- sm: small (padding: 0.5rem 1rem, font-size: 0.875rem)
- base: normal (padding: 0.75rem 1.5rem, font-size: 1rem)
- lg: large (padding: 1rem 2rem, font-size: 1.125rem)

**States:**
- Default
- Hover
- Active
- Disabled
- Loading

---

### Input
**Types:**
- Text
- Email
- Password
- Number
- Tel

**Sizes:**
- sm: height 2rem
- base: height 2.5rem
- lg: height 3rem

**States:**
- Default
- Focus
- Error
- Disabled

**Validation:**
- Required indicator
- Error message
- Success indicator

---

### Form Field
**Structure:**
```
Label (required *)
Input field
Error message (red, below input)
Helper text (gray, below input)
```

**Spacing:**
- Label to input: 0.5rem
- Input to error: 0.25rem
- Input to helper: 0.25rem

---

### Alert/Message
**Types:**
- Success (green background, green icon)
- Error (red background, red icon)
- Warning (yellow background, yellow icon)
- Info (blue background, blue icon)

**Structure:**
```
[Icon] Title
     Message text
[Close button]
```

---

### Card
**Structure:**
```
Card Container (shadow, border-radius)
  Header (optional)
  Body (content)
  Footer (optional)
```

**Variants:**
- Default
- Elevated (shadow-lg)
- Outlined (border)
- Flat (no shadow)

---

## Layout Patterns

### Form Layout
**Vertical Stack:**
- Form fields stacked vertically
- Each field takes full width
- Spacing between fields: 1.5rem

**Grid Layout:**
- 2 columns on md breakpoint
- 1 column on sm breakpoint
- Responsive grid

---

### Page Layout
**Auth Layout:**
- Centered card
- Max width: 400px
- Vertical centering
- Background: gray-100

**Dashboard Layout:**
- Sidebar (left)
- Header (top)
- Main content (center)
- Responsive: sidebar collapses on mobile

---

## Responsive Behavior

### Mobile (< 768px)
- Single column layouts
- Stacked forms
- Full-width inputs
- Touch-friendly buttons (min-height: 44px)

### Tablet (768px - 1024px)
- 2-column grids
- Side-by-side form fields
- Moderate padding

### Desktop (> 1024px)
- Multi-column layouts
- Max-width containers
- Optimized spacing

---

## Accessibility

### Focus States
- Visible focus ring (2px solid primary color)
- Focus offset: 2px
- Keyboard navigation support

### Color Contrast
- Minimum contrast ratio: 4.5:1 for normal text
- Minimum contrast ratio: 3:1 for large text
- WCAG AA compliant

### Screen Reader Support
- ARIA labels for interactive elements
- Semantic HTML
- Alt text for images
- Error announcements

---

## Animation

### Transitions
- Duration: 200ms (fast), 300ms (normal), 500ms (slow)
- Easing: ease-in-out
- Properties: transform, opacity, color

### Animations
- Fade in/out
- Slide up/down
- Scale
- Spin (for loading states)

---

## Form Validation Patterns

### Client-Side Validation
- Real-time validation on blur
- Submit-time validation
- Clear error messages
- Visual indicators (red border for errors, green for success)

### Error States
- Red border on input
- Red error text below input
- Shake animation on submit error
- Focus on first error field

### Success States
- Green border on input
- Green checkmark icon
- Success message

---

## Page-Specific Patterns

### Registration Page
**Layout:**
- Centered card
- Header: "Create Account"
- Form: vertical stack
- Footer: "Already have an account? Sign in"

**Form Fields:**
1. Login Name (text, required)
2. First Name (text, required)
3. Last Name (text, required)
4. Email (email, required)
5. Password (password, required, min 8 chars)
6. Confirm Password (password, required, must match)

**Actions:**
- Submit button (primary, full width)
- Cancel link (secondary)

**Feedback:**
- Success: Green alert, redirect to login
- Error: Red alert, show specific errors

---

## Iconography
**Icon Set:** Material Icons or Heroicons
**Sizes:**
- xs: 16px
- sm: 20px
- base: 24px
- lg: 32px
- xl: 40px

**Common Icons:**
- Check (success)
- Error (error)
- Warning (warning)
- Info (info)
- Eye (show password)
- Eye-off (hide password)
- User (user-related)
- Email (email-related)
- Lock (password-related)

---

## State Management

### Loading States
- Spinner on buttons
- Skeleton loaders for content
- Disabled inputs during submission

### Empty States
- Placeholder text
- Illustration
- Call-to-action button

---

## Dark Mode (Future)
**Considerations:**
- Invert light/dark colors
- Adjust contrast ratios
- Maintain brand identity
- User preference detection
