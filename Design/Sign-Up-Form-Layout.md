# Sign-Up Form — Visual Studio Designer Layout

This is a separate public User registration form. It uses the same navy, white, and green theme as LoginForm. Public registration must always create a `User`; the form has no role selector.

## Form properties

| Property | Value |
|---|---|
| Name | `SignupForm` |
| Text | `Create Account` |
| ClientSize | `700, 620` |
| FormBorderStyle | `FixedDialog` |
| MaximizeBox | `False` |
| StartPosition | `CenterParent` |
| BackColor | `#FFFFFF` |
| Font | `Segoe UI, 10 pt, Regular` |

## Panels

| Name | Location | Size | BackColor |
|---|---:|---:|---|
| `pnlBrand` | `0, 0` | `230, 620` | Navy `#18263B` |
| `pnlSignup` | `230, 0` | `470, 620` | White `#FFFFFF` |

## Brand panel controls

Coordinates are relative to `pnlBrand`.

| Name | Type | Text | Location | Size | Font / ForeColor |
|---|---|---|---:|---:|---|
| `pictureBoxLogo` | PictureBox | Pharmacy logo | `65, 56` | `100, 96` | `SizeMode=Zoom`; framed logo tile |
| `lblBrand` | Label | `✚ CAREPOINT PHARMACY` | `12, 184` | `212, 44` | Segoe UI, 12 pt, Bold / White |
| `lblBrandTitle` | Label | `CREATE YOUR ACCOUNT` | `12, 227` | `212, 90` | Segoe UI, 21.75 pt, Bold / White |
| `lblBrandDescription` | Label | `Browse medicines and manage prescriptions.` | `46, 330` | Auto-sized | Segoe UI, 9.75 pt, Regular / White |

Set brand labels' `BackColor=Transparent`.

## Sign-up controls

Coordinates are relative to `pnlSignup`.

| Name | Type | Text | Location | Size | Font / Color |
|---|---|---|---:|---:|---|
| `lblTitle` | Label | `Create your account` | `35, 36` | `400, 40` | Segoe UI, 21 pt, Bold / `#24364B` |
| `lblSubtitle` | Label | `Enter your details to get started.` | `38, 80` | `400, 24` | Segoe UI, 9.5 pt, Regular / `#5B6B7C` |
| `lblFullName` | Label | `FULL NAME` | `38, 127` | `400, 20` | Segoe UI, 9 pt, Bold / `#24364B` |
| `txtFullName` | TextBox | *(empty)* | `35, 150` | `400, 30` | Segoe UI, 10 pt / white |
| `lblEmail` | Label | `EMAIL ADDRESS` | `38, 195` | `400, 20` | Segoe UI, 9 pt, Bold / `#24364B` |
| `txtEmail` | TextBox | *(empty)* | `35, 218` | `400, 30` | Segoe UI, 10 pt / white |
| `lblPassword` | Label | `PASSWORD` | `38, 263` | `400, 20` | Segoe UI, 9 pt, Bold / `#24364B` |
| `txtPassword` | TextBox | *(empty)* | `35, 286` | `400, 30` | Segoe UI, 10 pt / white |
| `lblConfirmPassword` | Label | `CONFIRM PASSWORD` | `38, 331` | `400, 20` | Segoe UI, 9 pt, Bold / `#24364B` |
| `txtConfirmPassword` | TextBox | *(empty)* | `35, 354` | `400, 30` | Segoe UI, 10 pt / white |
| `chkShowPassword` | CheckBox | `Show passwords` | `35, 390` | Auto-sized | Segoe UI, 9 pt / `#5B6B7C` |
| `btnCreateAccount` | Button | `Create Account` | `35, 430` | `400, 44` | Segoe UI, 9.75 pt, Bold / white text, green `#2F8F68` |
| `lblMessage` | Label | *(empty)* | `35, 484` | `400, 36` | Segoe UI, 9 pt / error red `#A94442` |
| `lblExistingAccount` | Label | `Already have an account?` | `127, 536` | `163, 22` | Segoe UI, 9 pt / `#24364B` |
| `linkSignIn` | LinkLabel | `Sign in` | `298, 536` | `44, 15` | Segoe UI, 9 pt, Bold / green `#2F8F68` |

## Control properties

- Text boxes: `BorderStyle=FixedSingle`; password and confirm-password boxes set `UseSystemPasswordChar=True`.
- `chkShowPassword` shows or hides both password text boxes together.
- Button: `FlatStyle=Flat`, `FlatAppearance.BorderSize=0`, `Cursor=Hand`.
- Add controls to the appropriate panel, not directly to the form.
- Tab order: full name, email, password, confirm password, create account, sign in.
- Do not add a role dropdown to this form. The application supplies role `User` when it saves a public registration.

## Build it in Visual Studio

1. In Solution Explorer, right-click `PharmacyManagement/UI` → **Add** → **Windows Form** and name it `SignupForm.cs`.
2. Set the form properties above.
3. Add the two panels, then place each control inside its listed panel and set the properties from the tables.
4. Save the form. After the designer layout exists, connect `btnCreateAccount` to account validation and `linkSignIn` to close the form and return to LoginForm.

The login screen currently opens the shared account form. After this designer form is ready, its Create Account link will be connected to `SignupForm`; the shared account form will remain for administrator setup and pharmacist creation.
