# UI Mockups & Wireframes
## Lawn Care Simulator - User Interface Design

---

## DESIGN PRINCIPLES

### Mobile-First Approach
- **Touch-Friendly**: Minimum 44x44 pt touch targets (Apple/Google guidelines)
- **One-Handed Operation**: Critical controls within thumb reach
- **Clear Hierarchy**: Most important actions prominent
- **Minimize Text**: Icons + labels, avoid long paragraphs

### Visual Style
- **Clean & Modern**: Material Design 3 inspired
- **Nature Colors**: Greens, earth tones, sky blues
- **Readable Typography**: Sans-serif, high contrast
- **Subtle Animations**: Feedback for all interactions

---

## SCREEN 1: MAIN MENU

```
┌────────────────────────────────────────┐
│                                        │
│     🌱  LAWN CARE SIMULATOR  🌱       │
│                                        │
│    [Realistic Plant Growth Sim]       │
│                                        │
│    ╔══════════════════════════╗       │
│    ║    ▶  NEW GAME           ║       │
│    ╚══════════════════════════╝       │
│                                        │
│    ┌──────────────────────────┐       │
│    │    📁  LOAD GAME          │       │
│    └──────────────────────────┘       │
│                                        │
│    ┌──────────────────────────┐       │
│    │    ⚙️  SETTINGS           │       │
│    └──────────────────────────┘       │
│                                        │
│    ┌──────────────────────────┐       │
│    │    📖  TUTORIAL           │       │
│    └──────────────────────────┘       │
│                                        │
│    ┌──────────────────────────┐       │
│    │    ℹ️  ABOUT               │       │
│    └──────────────────────────┘       │
│                                        │
│              v1.0.0                    │
└────────────────────────────────────────┘
```

**Elements:**
- **Title**: Large, branded text with icon
- **Subtitle**: One-line description
- **Primary Action**: "New Game" - highlighted/elevated
- **Secondary Actions**: Load, Settings, Tutorial, About
- **Version Number**: Bottom corner (small)

**Interactions:**
- **New Game** → Lawn Setup Screen
- **Load Game** → Save File List
- **Settings** → Settings Screen
- **Tutorial** → Tutorial Intro
- **About** → Credits/Info

---

## SCREEN 2: LAWN SETUP (New Game)

```
┌────────────────────────────────────────┐
│  ←  LAWN SETUP                         │
├────────────────────────────────────────┤
│                                        │
│  Step 1/3: Choose Climate              │
│  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━  │
│                                        │
│  ┌──────────────────────────────────┐ │
│  │  🌲  COOL SEASON (Northern US)   │ │
│  │  Best for: Bluegrass, Fescue     │ │
│  │  ✓ Selected                      │ │
│  └──────────────────────────────────┘ │
│                                        │
│  ┌──────────────────────────────────┐ │
│  │  ☀️  WARM SEASON (Southern US)   │ │
│  │  Best for: Bermuda, Zoysia       │ │
│  │                                  │ │
│  └──────────────────────────────────┘ │
│                                        │
│  ┌──────────────────────────────────┐ │
│  │  🌳  TRANSITION ZONE              │ │
│  │  Best for: Tall Fescue           │ │
│  │                                  │ │
│  └──────────────────────────────────┘ │
│                                        │
│                     ┌──────────────┐  │
│                     │   NEXT  →    │  │
│                     └──────────────┘  │
└────────────────────────────────────────┘
```

**Step 2/3: Choose Lawn Size**
```
  Small (10x10m) - Easy, fast
  ● Medium (25x25m) - Recommended
  Large (50x50m) - Unlocks at Level 5
```

**Step 3/3: Choose Starting Grass**
```
  ● Kentucky Bluegrass (Available)
  Bermuda Grass (Locked - Level 5)
  Tall Fescue (Locked - Level 3)
```

---

## SCREEN 3: GAMEPLAY (Main Screen)

```
┌────────────────────────────────────────┐  STATUS BAR
│ ☀️ 72°F  💧 65%   📅 May 15   ⏸️  ⚙️   │
├────────────────────────────────────────┤
│                                        │
│     [  LAWN VIEW - 3D RENDER  ]       │
│                                        │
│         🌱🌱🌱🌱🌱🌱🌱🌱🌱🌱             │
│         🌱🌿🌱🌱🌱🌱🌱🌿🌱🌱             │
│         🌱🌱🌱🌱⚠️🌱🌱🌱🌱🌱             │
│         🌱🌱🌱🌱🌱🌱🌱🌱🌱🌱             │
│         🌱🌱🌱🌱🌱🌱🌿🌱🌱🌱             │
│                                        │
│     (Pinch to zoom, drag to pan)       │
│                                        │
├────────────────────────────────────────┤  STATS BAR
│ Health: ▓▓▓▓▓▓▓░░░ 70%   Height: 3.2" │
├────────────────────────────────────────┤
│                                        │  TOOL BAR
│  💧    🚜    🌾    🧪    ⏩    📊    │
│ Water  Mow  Fert  Herb  Time  Stats   │
│                                        │
└────────────────────────────────────────┘

```

**Top Status Bar:**
- **Weather Icon**: Current conditions (sun, cloud, rain)
- **Temperature**: Current temp
- **Soil Moisture**: Average %
- **Date**: Current game date
- **Pause Button**: ⏸️
- **Settings**: ⚙️

**Main View:**
- **3D Lawn Render**: Top-down or isometric view
- **Visual Indicators**:
  - Healthy grass: Deep green
  - Stressed grass: Yellow-green
  - Weeds: Different color (dandelions yellow, etc.)
  - Dead patches: Brown
- **Touch Interactions**:
  - **Tap**: Select cell (show details)
  - **Drag**: Pan camera
  - **Pinch**: Zoom in/out
  - **Two-finger rotate**: Change viewing angle

**Stats Bar:**
- **Health**: Visual bar + percentage
- **Average Height**: Inches or cm
- **Other Stats**: Weed coverage, density

**Tool Bar (Bottom):**
- **Water**: Watering tool
- **Mow**: Mowing tool
- **Fertilize**: Fertilizer application
- **Herbicide**: Weed killer
- **Time-Lapse**: Fast-forward time
- **Stats**: Detailed statistics view

---

## SCREEN 4: TOOL - WATERING

```
┌────────────────────────────────────────┐
│  WATERING TOOL                    [X]  │
├────────────────────────────────────────┤
│                                        │
│  Tap lawn to water area                │
│                                        │
│  ╔══════════════════════════════════╗ │
│  ║  Amount:  [────●──────] 15mm    ║ │
│  ╚══════════════════════════════════╝ │
│                                        │
│  ╔══════════════════════════════════╗ │
│  ║  Radius:  [──●────────] 2.0m    ║ │
│  ╚══════════════════════════════════╝ │
│                                        │
│  ┌──────────────────────────────────┐ │
│  │  💡 TIP: Water deeply but        │ │
│  │  infrequently (1" per week)      │ │
│  └──────────────────────────────────┘ │
│                                        │
│         [    APPLY WATER    ]          │
│                                        │
└────────────────────────────────────────┘
```

**Features:**
- **Sliders**: Adjust amount and radius
- **Visual Preview**: Show affected area on lawn
- **Tip Box**: Educational guidance
- **Apply Button**: Execute action

---

## SCREEN 5: TIME-LAPSE UI

```
┌────────────────────────────────────────┐
│  ⏩  TIME-LAPSE                         │
├────────────────────────────────────────┤
│                                        │
│  Fast-forward to see long-term effects │
│                                        │
│  Duration:                             │
│  ┌──────┐ ┌──────┐ ┌──────┐ ┌──────┐ │
│  │ 1 DAY│ │3 DAYS│ │1 WEEK│ │1 MTH │ │
│  └──────┘ └──────┘ └──────┘ └──────┘ │
│             ✓ Selected                 │
│                                        │
│  ┌────────────────────────────────────┐│
│  │ ⚙️ Options:                        ││
│  │                                    ││
│  │ ☐ Pause for significant events    ││
│  │ ☐ Show growth animation           ││
│  └────────────────────────────────────┘│
│                                        │
│  ┌──────────────────────────────────┐ │
│  │  ⚠️  WARNING: You cannot water    │ │
│  │  or perform actions during        │ │
│  │  time-lapse. Ensure lawn is       │ │
│  │  properly prepared.               │ │
│  └──────────────────────────────────┘ │
│                                        │
│       [CANCEL]      [START ⏩]         │
│                                        │
└────────────────────────────────────────┘
```

---

## SCREEN 6: TIME-LAPSE PROGRESS

```
┌────────────────────────────────────────┐
│  ⏩  TIME-LAPSING...                    │
├────────────────────────────────────────┤
│                                        │
│     [  ACCELERATED LAWN VIEW  ]       │
│                                        │
│      (Grass visibly growing)           │
│                                        │
├────────────────────────────────────────┤
│                                        │
│  Progress: ▓▓▓▓▓▓▓▓▓░░░░░░  65%       │
│                                        │
│  Day 5 of 7                            │
│  Current Date: May 20, 2024            │
│                                        │
│  ┌────────────────────────────────────┐│
│  │  📊 Live Stats:                    ││
│  │  • Avg Height: 2.8" → 4.1"         ││
│  │  • Health: 70% → 75%               ││
│  │  • Weed Coverage: 5% → 8%          ││
│  └────────────────────────────────────┘│
│                                        │
│  ⏸️ Events Timeline:                    │
│  ━━━━━━━●━━━━━━━━━━━━━━━━━━━━━━━━━━  │
│       Day 3: Heavy rainfall            │
│                                        │
│             [  ⏸️  PAUSE  ]             │
│             [  ❌  CANCEL ]             │
│                                        │
└────────────────────────────────────────┘
```

**Features:**
- **Animated Lawn**: Show grass growing visually
- **Progress Bar**: Current progress
- **Live Stats**: Key metrics updating in real-time
- **Events Timeline**: Show significant events (rain, extreme heat, etc.)
- **Pause/Cancel**: User can interrupt

---

## SCREEN 7: STATISTICS DASHBOARD

```
┌────────────────────────────────────────┐
│  ←  LAWN STATISTICS                    │
├────────────────────────────────────────┤
│                                        │
│  📊 OVERALL HEALTH           ✓ 78%    │
│  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━  │
│                                        │
│  GRASS CONDITION:                      │
│  ┌────────────────────────────────────┐│
│  │ Height:       ▓▓▓▓▓▓░░░  3.2"      ││
│  │ Density:      ▓▓▓▓▓▓▓▓░  82%       ││
│  │ Color:        ▓▓▓▓▓▓▓░░  Good      ││
│  └────────────────────────────────────┘│
│                                        │
│  SOIL ANALYSIS:                        │
│  ┌────────────────────────────────────┐│
│  │ Moisture:     ▓▓▓▓▓▓░░░  65%       ││
│  │ Nitrogen:     ▓▓▓▓░░░░░  45% ⚠️    ││
│  │ pH:           6.8 (Optimal)        ││
│  └────────────────────────────────────┘│
│                                        │
│  ISSUES:                               │
│  ⚠️  Low nitrogen - Apply fertilizer   │
│  ⚠️  Weeds detected in 3 areas         │
│                                        │
│  RECOMMENDATIONS:                      │
│  1. Apply high-N fertilizer (20-5-10)  │
│  2. Spot-treat weeds with herbicide    │
│  3. Mow when grass reaches 4"          │
│                                        │
│       [  VIEW DETAILED REPORT  ]       │
│                                        │
└────────────────────────────────────────┘
```

---

## SCREEN 8: CHALLENGES

```
┌────────────────────────────────────────┐
│  ←  CHALLENGES                         │
├────────────────────────────────────────┤
│                                        │
│  ACTIVE CHALLENGE:                     │
│  ╔══════════════════════════════════╗ │
│  ║  🎯 "The Comeback"                ║ │
│  ║                                  ║ │
│  ║  Restore lawn health to 80%      ║ │
│  ║  within 30 days                  ║ │
│  ║                                  ║ │
│  ║  Progress: ▓▓▓▓▓░░░░░  50%       ║ │
│  ║  Time Left: 18 days              ║ │
│  ║                                  ║ │
│  ║  Reward: 500 coins + XP          ║ │
│  ╚══════════════════════════════════╝ │
│                                        │
│  AVAILABLE CHALLENGES:                 │
│  ┌──────────────────────────────────┐ │
│  │ 🌱 Weed Warrior                  │ │
│  │ Eliminate crabgrass from lawn    │ │
│  │ Reward: Unlock Bermuda Grass     │ │
│  │            [  START  ]           │ │
│  └──────────────────────────────────┘ │
│                                        │
│  ┌──────────────────────────────────┐ │
│  │ 🏆 Perfect Green                 │ │
│  │ Maintain 90% health for 60 days  │ │
│  │ Reward: 1000 coins               │ │
│  │            [🔒 Level 5]          │ │
│  └──────────────────────────────────┘ │
│                                        │
└────────────────────────────────────────┘
```

---

## SCREEN 9: TUTORIAL OVERLAY

```
┌────────────────────────────────────────┐
│          TUTORIAL (Step 1/5)           │
├────────────────────────────────────────┤
│                                        │
│           👋 WELCOME!                  │
│                                        │
│  This is your lawn. It's looking a     │
│  bit yellow because it needs water.    │
│                                        │
│     ┌────────────────────────┐        │
│     │                        │        │
│     │    [LAWN VIEW WITH     │        │
│     │     HIGHLIGHT ARROW]   │        │
│     │          ↓             │        │
│     │      Yellow grass      │        │
│     │                        │        │
│     └────────────────────────┘        │
│                                        │
│  💡 TIP: Healthy grass is deep green.  │
│  Yellow grass indicates stress.        │
│                                        │
│  Tap the 💧 WATER button below to      │
│  start watering.                       │
│                                        │
│               [  NEXT  ]               │
│         (or tap water button)          │
│                                        │
└────────────────────────────────────────┘
```

**Tutorial Flow:**
1. **Welcome & Identify Problem** (yellow grass)
2. **Watering** (tap water tool, select area)
3. **Time-Lapse** (see results in 3 days)
4. **Mowing** (grass is too tall, apply 1/3 rule)
5. **Fertilizing** (introduce nutrients)
6. **Complete** (You're ready!)

---

## UI COMPONENT LIBRARY

### Buttons

**Primary Button:**
```
┌──────────────────┐
│   ▶  ACTION      │  ← Large, filled, bright color
└──────────────────┘
```

**Secondary Button:**
```
┌──────────────────┐
│   📁  ACTION      │  ← Outlined, neutral color
└──────────────────┘
```

**Icon Button:**
```
  ⚙️  ← Square, minimum 44x44pt
```

### Input Elements

**Slider:**
```
Label: ┌─────●───────┐ Value
       0             100
```

**Toggle:**
```
☑️ Option enabled
☐ Option disabled
```

**Radio Buttons:**
```
● Selected option
○ Unselected option
```

### Info Elements

**Status Bar:**
```
━━━━━━━━▓▓░░░░  75%
```

**Tooltip/Hint:**
```
┌────────────────────┐
│ 💡 This is a tip   │
└────────────────────┘
```

**Warning:**
```
┌────────────────────┐
│ ⚠️  Warning message │
└────────────────────┘
```

### Cards

**Info Card:**
```
╔══════════════════╗
║  Title           ║
║                  ║
║  Content here    ║
╚══════════════════╝
```

**Selection Card:**
```
┌──────────────────┐
│  Option Title    │
│  Description     │
│  ✓ Selected      │
└──────────────────┘
```

---

## COLOR PALETTE

### Primary Colors
- **Grass Green**: #2E7D32 (Deep green - healthy grass)
- **Sky Blue**: #0288D1 (Water, sky)
- **Earth Brown**: #5D4037 (Soil, dead grass)

### Secondary Colors
- **Yellow-Green**: #AED581 (Stressed grass)
- **Tan**: #D7CCC8 (Dormant grass)
- **Bright Green**: #4CAF50 (UI accents)

### Semantic Colors
- **Success**: #4CAF50 (Green)
- **Warning**: #FF9800 (Orange)
- **Error**: #F44336 (Red)
- **Info**: #2196F3 (Blue)

### Backgrounds
- **Primary BG**: #FAFAFA (Light gray)
- **Card BG**: #FFFFFF (White)
- **Dark Mode BG**: #121212 (Near black)

---

## TYPOGRAPHY

### Font Family
- **Primary**: Roboto (Android standard)
- **Fallback**: System Sans-Serif

### Type Scale
- **H1 (Page Title)**: 24sp, Bold
- **H2 (Section Header)**: 20sp, Medium
- **H3 (Card Title)**: 16sp, Medium
- **Body**: 14sp, Regular
- **Caption**: 12sp, Regular
- **Button Text**: 14sp, Medium, All Caps

### Text Colors
- **Primary Text**: #000000 (Black, 87% opacity)
- **Secondary Text**: #000000 (54% opacity)
- **Hint Text**: #000000 (38% opacity)
- **On Dark**: #FFFFFF (White, 87% opacity)

---

## ACCESSIBILITY CONSIDERATIONS

### Touch Targets
- **Minimum**: 44x44 pt (Apple) / 48x48 dp (Android)
- **Optimal**: 56x56 dp for primary actions

### Contrast Ratios
- **Normal Text**: 4.5:1 minimum (WCAG AA)
- **Large Text**: 3:1 minimum
- **UI Elements**: 3:1 minimum

### Screen Reader Support
- All interactive elements have labels
- Images have alt text
- Complex controls have descriptions

### Text Sizing
- Support dynamic type (user can increase text size)
- Minimum body text: 14sp

---

## ANIMATION & TRANSITIONS

### Timing
- **Fast**: 150ms (simple fade)
- **Standard**: 300ms (most transitions)
- **Slow**: 500ms (complex animations)

### Easing
- **Accelerate**: Ease-in (leaving screen)
- **Decelerate**: Ease-out (entering screen)
- **Standard**: Ease-in-out (within screen)

### Common Animations
- **Button Press**: Scale down 0.95x + ripple effect
- **Screen Transition**: Slide + fade (300ms)
- **Card Expand**: Expand from center (300ms)
- **Toast/Snackbar**: Slide up from bottom (150ms)

---

## RESPONSIVE DESIGN

### Breakpoints
- **Small Phone**: 320-480dp width
- **Standard Phone**: 480-600dp width
- **Large Phone/Phablet**: 600-720dp width
- **Tablet**: 720dp+ width

### Adaptations
- **Tablet**: Two-column layout (lawn view + stats sidebar)
- **Landscape**: Adjust tool bar to side panel
- **Small Screens**: Stack UI elements vertically

---

## NEXT STEPS

1. **Create High-Fidelity Mockups**: Use Figma or Adobe XD
2. **Interactive Prototype**: Test flow with clickable prototype
3. **User Testing**: 5-10 users test prototype, gather feedback
4. **Iterate Design**: Refine based on feedback
5. **Create UI Assets**: Export all icons, buttons, backgrounds
6. **Implement in Unity**: Build UI using Unity UI Toolkit/uGUI

---

**Last Updated:** 2025-10-25
**Version:** 1.0
**Status:** WIREFRAME STAGE - Ready for High-Fidelity Design
