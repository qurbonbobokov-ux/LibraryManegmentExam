# AUREVA LIBRARY - Design Component Reference

## 🎨 Color System

```
Dark Teal Background:     #1a3a3a
Medium Teal:             #2d5a5a
Light Text:              #e5e7eb
Muted Text:              #9ca3af
Dark Muted:              #6b7280
Accent Green:            #4ade80
Border Color:            #374151
```

### Color Usage
- **Dark Teal** (`#1a3a3a`) - Page backgrounds, sections
- **Medium Teal** (`#2d5a5a`) - Featured sections, cards
- **Green** (`#4ade80`) - CTAs, highlights, hover states
- **Light Text** (`#e5e7eb`) - Primary text on dark
- **Muted** (`#9ca3af`) - Secondary text, descriptions

---

## 📐 Typography

### Font Family
```css
font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', 
             Roboto, 'Helvetica Neue', Arial, sans-serif;
```

### Heading Sizes
- **H1 (Hero Title)**: 3.5rem (desktop), 2.5rem (mobile)
- **H2 (Section Title)**: 2rem
- **H3 (Card Title)**: 1.25rem
- **H4 (Category Title)**: 1.25rem
- **H5 (Feature Title)**: 1rem

### Font Weights
- **Regular**: 400
- **Medium**: 500
- **Semibold**: 600
- **Bold**: 700

---

## 🧩 Components

### 1. Navigation Bar
```html
<!-- Dark teal background -->
<nav class="navbar navbar-dark bg-dark">
    <!-- Brand: AUREVA LIBRARY in light text -->
    <!-- Links: Light text, green on hover -->
    <!-- Auth buttons: Outline buttons -->
</nav>
```
**Height**: 56-60px
**Padding**: 1rem 0
**Sticky**: Fixed to top

---

### 2. Hero Section
```css
.hero-section {
    background: linear-gradient(135deg, #1a3a3a 0%, #2d5a5a 100%);
    padding: 100px 0;
    min-height: 500px;
}
```

**Components:**
- Hero Label (green, small text)
- Hero Title (large, light text)
- Hero Description (muted text)
- Search Bar (transparent inputs)
- Stats Card (glass-morphism effect)

---

### 3. Book Card
```css
.book-card {
    background-color: rgba(0, 0, 0, 0.4);
    border: 1px solid #374151;
    border-radius: 12px;
    overflow: hidden;
}

.book-card:hover {
    transform: translateY(-5px);
    border-color: #4ade80;
    box-shadow: 0 20px 40px rgba(74, 222, 128, 0.1);
}
```

**Layers (top to bottom):**
1. Book Image (250px height)
2. Book Info (category badge + status)
3. Book Details (title, author, description)
4. Book Footer (copies, view button)

**Status Badge:**
- Available: Green background
- Busy: Red background

---

### 4. Stats Card
```css
.stats-card {
    background-color: rgba(0, 0, 0, 0.3);
    border: 1px solid #374151;
    backdrop-filter: blur(10px);
    padding: 2rem;
    display: flex;
    justify-content: space-around;
}
```

**Contents:**
- Total Books (large green number)
- Available (large green number)
- Active Borrowings (large green number)

---

### 5. Category Card
```css
.category-card {
    background-color: rgba(0, 0, 0, 0.4);
    border: 1px solid #374151;
    border-radius: 12px;
    padding: 2rem;
}

.category-card:hover {
    border-color: #4ade80;
    background-color: rgba(74, 222, 128, 0.05);
}
```

**Content:**
- Category Name (h4)
- Description (muted text)

---

### 6. Buttons

#### Primary (Green)
```css
.btn-success {
    background-color: #4ade80;
    color: #000;
    border: none;
}

.btn-success:hover {
    background-color: #22c55e;
}
```

#### Outline
```css
.btn-outline-light {
    border: 1px solid #e5e7eb;
    color: #e5e7eb;
}

.btn-outline-light:hover {
    background-color: #e5e7eb;
    color: #000;
}
```

---

### 7. Search Bar
```css
.search-bar {
    display: flex;
    gap: 0.5rem;
}

.search-bar .form-control {
    background-color: rgba(255, 255, 255, 0.1);
    border: 1px solid #374151;
    color: #e5e7eb;
}

.search-bar .form-control:focus {
    border-color: #4ade80;
    box-shadow: 0 0 0 0.2rem rgba(74, 222, 128, 0.25);
}
```

---

## 📏 Spacing Scale

```
xs: 0.25rem
sm: 0.5rem
md: 1rem
lg: 1.5rem
xl: 2rem
2xl: 3rem
4xl: 4rem
```

**Applied as:**
- **Section Padding**: 100px (4rem) top/bottom
- **Container Padding**: 1.5rem on mobile, 2rem+ on desktop
- **Card Padding**: 1.5rem-2rem
- **Gap Between Items**: 1rem-2rem

---

## 🎞️ Animations & Transitions

```css
/* Card Hover */
transform: translateY(-5px);
transition: all 0.3s ease;

/* Border Hover */
border-color: #4ade80;
transition: border-color 0.3s;

/* Button Hover */
background-color: #22c55e;
transform: translateY(-2px);
box-shadow: 0 10px 20px rgba(74, 222, 128, 0.2);

/* Fade In */
opacity: 0 -> 1
transition: opacity 0.3s ease;
```

---

## 📱 Responsive Breakpoints

### Desktop (≥992px)
```
Hero: 2-column layout
Cards: 3 per row
Font Sizes: Full
Nav: Horizontal menu
```

### Tablet (≥768px)
```
Hero: 2-column layout
Cards: 2 per row
Font Sizes: Slightly reduced
Nav: Horizontal menu with toggle
```

### Mobile (<768px)
```
Hero: 1-column (stacked)
Cards: 1 per row
Font Sizes: Reduced (hero title: 2.5rem)
Nav: Hamburger menu
Search: Stacked vertically
Stats: Vertical flex
```

---

## 🌐 Layout Grid

**Desktop Container:** max-width: 1140px
**Padding**: 1.5rem sides on mobile, 3rem on desktop
**Gap**: 1.5rem-2rem between grid items
**Rows**: Bootstrap's row with g-4 (1.5rem gap)

---

## 📖 Page Sections Order

```
1. Navigation Bar (sticky)
   ├─ Brand logo
   ├─ Links
   └─ Auth buttons

2. Hero Section
   ├─ Hero Label
   ├─ Hero Title
   ├─ Description
   ├─ Search Bar
   └─ Stats Card

3. Featured Books Section
   ├─ Section Header
   └─ 3 Featured Book Cards

4. Categories Section
   ├─ Section Title
   └─ 3 Category Cards

5. Admin Section
   ├─ Admin Label
   ├─ Admin Title
   └─ Admin Button

6. Footer
   ├─ Branding
   ├─ Description
   └─ Copyright
```

---

## 🎯 Visual Hierarchy

1. **Hero Title** - Largest, brightest (light text on dark)
2. **Section Titles** - Large, emphasized
3. **Card Titles** - Medium size
4. **Body Text** - Regular size
5. **Labels/Badges** - Small, muted

---

## 💫 Special Effects

### Glass-Morphism (Stats Card)
```css
background-color: rgba(0, 0, 0, 0.3);
backdrop-filter: blur(10px);
border: 1px solid rgba(255, 255, 255, 0.1);
```

### Gradient Background (Hero)
```css
background: linear-gradient(135deg, #1a3a3a 0%, #2d5a5a 100%);
```

### Hover Glow (Book Card)
```css
box-shadow: 0 20px 40px rgba(74, 222, 128, 0.1);
```

---

## 🔄 CSS Classes Used

### Layout
- `.hero-section` - Hero area
- `.featured-section` - Featured books area
- `.categories-section` - Categories area
- `.admin-section` - Admin CTA area

### Components
- `.stats-card` - Stats display
- `.book-card` - Book item
- `.category-card` - Category item
- `.section-header` - Section title area

### Elements
- `.hero-title` - Main heading
- `.hero-label` - Small label
- `.book-image` - Book cover
- `.book-status` - Availability badge
- `.stat-number` - Large number
- `.btn-success` - Green button
- `.btn-outline-light` - Light outline button

---

## 🚀 Performance Notes

- Uses CSS transforms for smooth animations
- Minimal JavaScript needed
- Lightweight styles (no large icon libraries inline)
- Optimized for all screen sizes
- Fast paint times (no complex filters except backdrop-blur)

---

## ✅ Design Checklist

- [x] Color system defined
- [x] Typography hierarchy set
- [x] Responsive breakpoints
- [x] Component styles
- [x] Animation/transitions
- [x] Spacing scale
- [x] Navigation styling
- [x] Footer styling
- [x] Button variants
- [x] Card designs
- [x] Hero section
- [x] Featured content
- [x] Categories section
- [x] Admin CTA section

---

This design guide ensures consistency across your LibraryManagement project with the premium AUREVA aesthetic.
