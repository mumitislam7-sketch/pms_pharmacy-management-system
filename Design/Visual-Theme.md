# Pharmacy Management System — Visual Theme

Use the latest split-screen login reference for layout: a dark left brand panel, a white form area, and a clear primary action. Use a small amount of green for the primary button and selected accents. Keep the pharmacy app's own branding; do not copy the museum logo or text from the reference images.

## Color palette

Use the split-screen reference as the base: a dark brand panel, a clean white work area, and green accents for key actions. The values below are approximate and can be adjusted in the Windows Forms designer.

| Use | Color | Hex |
|---|---|---|
| Brand/navigation panel | Deep navy | `#18263B` |
| Main work surface | White | `#FFFFFF` |
| Primary button and action accent | Pharmacy green | `#2F8F68` |
| Brand highlight / hover accent | Light green | `#62C394` |
| Soft supporting surface | Pale mint | `#EAF6EF` |
| Optional supporting blue | Cool blue | `#6FA9D6` |
| Heading and body text | Deep blue-gray | `#24364B` |
| Muted supporting text | Slate | `#5B6B7C` |
| Text on dark panel or green button | White | `#FFFFFF` |

## Visual rules

- Use a navy panel for branding/navigation and a white area for forms and working content.
- Use green for the primary action, selected states, and small brand accents. Keep most surfaces white or navy so green remains easy to notice.
- Use pale mint or cool blue only for secondary cards and subtle status backgrounds.
- Use large, bold headings with smaller, calm supporting text.
- Keep labels and controls readable: use deep blue-gray text on white and pale surfaces, and white text on navy and green surfaces.
- Use capsule, medicine, or science imagery sparingly in decorative areas. Keep text fields and data grids on quiet, uncluttered surfaces.
- Apply the same palette to the login, user, pharmacist, and admin screens. Use status colors only when they communicate a real status, such as an error or warning.
- Build the layout in the Visual Studio Windows Forms designer; this guide defines the theme, not a fixed screen layout.

## Main form size

Use a fixed client area of **1000 × 650 pixels** for the login form and the three role landing forms. In the Windows Forms designer, set `ClientSize` to `1000, 650`, `FormBorderStyle` to `FixedSingle`, and `MaximizeBox` to `False`. Set `StartPosition` to `CenterScreen` for the login form and `CenterParent` for role landing forms opened from it. This is a practical desktop size, not a universal Windows standard; the outer window will be slightly larger than the client area because of its title bar and borders.
