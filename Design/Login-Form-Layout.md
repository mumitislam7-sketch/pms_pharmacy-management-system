# Login Form — Visual Studio Designer Layout

This layout is for the 1000 × 650 fixed client area and follows the supplied split-screen reference, with navy branding, a white login area, and green action accents. Coordinates for controls placed inside a panel are relative to that panel's top-left corner.

## Form properties

| Property | Value |
|---|---|
| Name | `LoginForm` |
| Text | `Pharmacy Management — Sign in` |
| ClientSize | `1000, 650` |
| FormBorderStyle | `FixedSingle` |
| MaximizeBox | `False` |
| StartPosition | `CenterScreen` |
| BackColor | `#FFFFFF` |
| Font | `Segoe UI, 10 pt, Regular` |

## Panels

| Name | Location | Size | BackColor | Other properties |
|---|---:|---:|---|---|
| `pnlBrand` | `0, 0` | `350, 650` | `#18263B` | `BorderStyle=None` |
| `pnlLogin` | `350, 0` | `650, 650` | `#FFFFFF` | `BorderStyle=None` |

## Brand panel controls

All positions below are relative to `pnlBrand`.

| Name | Type | Text | Location | Size | Font | ForeColor |
|---|---|---|---:|---:|---|---|
| `pictureBox1` | PictureBox | Pharmacy logo | `119, 129` | `100, 96` | `SizeMode=Zoom`; `BackColor=Transparent` |
| `lblBrand` | Label | `✚ CAREPOINT PHARMACY` | `32, 250` | `285, 36` | Segoe UI, 15.75 pt, Bold | `#FFFFFF` |
| `lblHero` | Label | `PHARMACY CARE, MADE SIMPLE` | `32, 286` | `285, 76` | Segoe UI, 14.25 pt, Bold | `#FFFFFF` |

For these labels set `BackColor=Transparent`. Keep the left panel mostly open; an optional medicine or capsule picture can go near the lower left if you have an image you want to use.

## Login panel controls

All positions below are relative to `pnlLogin`.

| Name | Type | Text | Location | Size | Font | ForeColor / BackColor |
|---|---|---|---:|---:|---|---|
| `lblTitle` | Label | `Welcome back` | `60, 88` | `530, 44` | Segoe UI, 18 pt, Bold | ForeColor `#24364B`; BackColor Transparent |
| `lblSubtitle` | Label | `Sign in to continue to your account.` | `63, 137` | `520, 28` | Segoe UI, 11.25 pt, Regular | ForeColor `#5B6B7C`; BackColor Transparent |
| `lblRole` | Label | `SIGN IN AS` | `60, 184` | `530, 22` | Segoe UI, 9.75 pt, Bold | ForeColor `#24364B`; BackColor Transparent |
| `cmbRole` | ComboBox | Items: `User`, `Admin`, `Pharmacist` | `60, 210` | `530, 28` | Segoe UI, 9 pt, Regular | ForeColor `#24364B`; BackColor `#FFFFFF` |
| `lblEmail` | Label | `EMAIL ADDRESS:` | `60, 260` | `520, 22` | Segoe UI, 9.75 pt, Bold | ForeColor `#24364B`; BackColor Transparent |
| `txtEmail` | TextBox | *(empty)* | `60, 286` | `530, 27` | Segoe UI, 11.25 pt, Regular | ForeColor `#24364B`; BackColor `#FFFFFF` |
| `lblPassword` | Label | `PASSWORD:` | `60, 339` | `520, 22` | Segoe UI, 9.75 pt, Bold | ForeColor `#24364B`; BackColor Transparent |
| `txtPassword` | TextBox | *(empty)* | `60, 365` | `530, 27` | Segoe UI, 11.25 pt, Regular | ForeColor `#24364B`; BackColor `#FFFFFF` |
| `chkShowPassword` | CheckBox | `Show password` | `60, 405` | `111, 19` | Segoe UI, 9 pt, Regular | ForeColor `#5B6B7C`; BackColor Transparent |
| `btnSingIn` | Button | `Sign In` | `202, 454` | `245, 46` | Segoe UI, 11.25 pt, Bold | ForeColor `#FFFFFF`; BackColor `#2F8F68` |
| `lblMessage` | Label | *(empty)* | `60, 508` | `530, 32` | Segoe UI, 9 pt, Regular | ForeColor `#A94442`; BackColor Transparent |
| `lblSignin` | Label | `Don't have an account?` | `190, 550` | `152, 17` | Segoe UI, 9.75 pt, Regular | ForeColor `#24364B` |
| `linkLabel1` | LinkLabel | `Create Account` | `350, 550` | `104, 17` | Segoe UI, 9.75 pt, Bold | LinkColor `#2F8F68` |
| `linkFirstAdmin` | LinkLabel | `First run? Set up the administrator` | `210, 584` | `231, 17` | Segoe UI, 9 pt, Regular | LinkColor `#2F8F68` |

## Control-specific properties

- `txtPassword.UseSystemPasswordChar = True`.
- `cmbRole.DropDownStyle=DropDownList`; list `User`, `Admin`, and `Pharmacist`. The app selects `User` by default and checks the selected role against the signed-in account.
- Keep the role selector as a full-width field with its own `SIGN IN AS` label above it; do not leave it as a small unlabeled box beside the email label.
- `chkShowPassword.CheckedChanged` toggles `txtPassword.UseSystemPasswordChar`.
- Both text boxes: `BorderStyle=FixedSingle`, `TabIndex` in reading order, and `Anchor=Top, Left, Right`.
- Buttons: `FlatStyle=Flat`, `Cursor=Hand`; set `FlatAppearance.BorderSize=0` for the green sign-in button. Keep a subtle green outline on the pale-mint sign-up button if desired.
- Labels: `AutoSize=False` when a specific width and height are listed; set `TextAlign=MiddleLeft`.
- Set the `TabIndex` order to email, password, sign in, sign up, administrator setup.

## Build order in Visual Studio

1. Add the two panels and set their properties first.
2. Add the brand labels to `pnlBrand`.
3. Add the title, labels, text boxes, buttons, admin link, and message label to `pnlLogin`.
4. Use **View → Other Windows → Toolbox** to drag controls. Set each control's `(Name)`, `Text`, `Location`, `Size`, `Font`, `ForeColor`, and `BackColor` in the Properties window.
5. Save and open the form designer again to check the spacing.

The current form uses these named controls in `InitializeComponent`. Keep the names when editing the layout in Designer; the login logic reads `txtEmail`, `txtPassword`, and `cmbRole`, and wires `btnSingIn` and `linkLabel1` to their actions.
