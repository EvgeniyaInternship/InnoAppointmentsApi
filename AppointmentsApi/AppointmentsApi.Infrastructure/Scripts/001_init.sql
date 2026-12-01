CREATE TABLE IF NOT EXISTS "DoctorWorkingHours" (
    "Id" uuid PRIMARY KEY,
    "DoctorId" uuid NOT NULL,
    "DayOfWeek" integer NOT NULL,
    "StartTime" time NOT NULL,
    "EndTime" time NOT NULL
);

CREATE INDEX IF NOT EXISTS "IX_DoctorWorkingHours_DoctorId"
    ON "DoctorWorkingHours" ("DoctorId");

CREATE TABLE IF NOT EXISTS "ScheduleExceptions" (
    "Id" uuid PRIMARY KEY,
    "DoctorId" uuid NOT NULL,
    "Date" date NOT NULL,
    "Type" integer NOT NULL,
    "StartTime" time NULL,
    "EndTime" time NULL
);

CREATE INDEX IF NOT EXISTS "IX_ScheduleExceptions_DoctorId"
    ON "ScheduleExceptions" ("DoctorId");

CREATE TABLE IF NOT EXISTS "Appointments" (
    "Id" uuid PRIMARY KEY,
    "DoctorId" uuid NOT NULL,
    "PatientId" uuid NOT NULL,
    "ServiceId" uuid NOT NULL,
    "StartsAt" timestamp with time zone NOT NULL,
    "EndsAt" timestamp with time zone NOT NULL,
    "Status" integer NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL
);

CREATE INDEX IF NOT EXISTS "IX_Appointments_DoctorId"
    ON "Appointments" ("DoctorId");

CREATE TABLE IF NOT EXISTS "AppointmentResults" (
    "Id" uuid PRIMARY KEY,
    "AppointmentId" uuid NOT NULL UNIQUE,
    "Title" text NOT NULL,
    "Description" text NOT NULL,
    "Recommendations" text NOT NULL
);
