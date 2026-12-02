# ASP.Net--Medical-Shasthosheba-

A web-based medical app for Bangladesh with separate **patient** and **doctor** dashboards. Patients can find top-rated doctors by specialty, and doctors can manage their patient queue.

Built with ASP.NET Core MVC.

## Built for Bangladesh

- **Bangla + English**: one-tap language switch
- **Verified doctors**: BMDC registration is checked before a doctor is listed
- **Local time**: appointments use Bangladesh time

## Features

### Patient
- Registration and login
- Age question after first login (Under 18 / 18-39 / 40-49 / 50+)
- Personal daily guidance based on age group
- Browse doctors by specialty
- Top-rated, fast-reply doctors shown first
- Book appointments
- Help section

### Doctor
- Separate Doctor Portal
- Patient queue (longest-waiting first)
- Reply time and rating always visible

### Specialties
General Medicine, Orthopedics, Neurology, Gynecology, Ophthalmology, Cardiology, Pediatrics, ENT, Dermatology, Psychiatry, Dentistry, Urology

## How doctors are ranked

| Factor | Weight |
|---|---|
| Patient rating | 35% |
| Reply speed | 30% |
| Experience | 20% |
| Follow-up quality | 15% |

Badges: **Top Pick** (best overall mix), **Fast Replier** (usually answers within 15 min), **Experienced** (10+ years and BMDC verified).
Doctors who do not reply move down the list.

## Age-based guidance

| Age group | Focus |
|---|---|
| Under 18 | Guardian gets the reminders |
| 18-39 | Lifestyle and yearly checkups |
| 40-49 | BP and sugar screening |
| 50+ | Medicines, vitals, home nurse |

## Planned features

- Home nursing for patients aged 50+
- Shared medical history (prescriptions, reports, images)
- Daily notifications and reminders

## Tech stack

- ASP.NET Core MVC (C#)
- Entity Framework Core (Code First)
- Bootstrap, jQuery
- Database: SQL Server / MySQL





![Home](screenshots/home.png)
<img width="1341" height="597" alt="image" src="https://github.com/user-attachments/assets/ae486d09-f6e3-48dd-a203-7efb16f3a188" />

![Patient Dashboard](screenshots/patient.png)
<img width="1916" height="707" alt="image" src="https://github.com/user-attachments/assets/29636901-67f2-44a6-a0d6-eea722ffcc1e" />

![Doctor Portal](screenshots/doctor-portal.png)
<img width="1352" height="601" alt="image" src="https://github.com/user-attachments/assets/e5ce9097-3fc5-470d-b746-d6e7ef045cc5" />


## Author
**Jobaer Al Sajid**
