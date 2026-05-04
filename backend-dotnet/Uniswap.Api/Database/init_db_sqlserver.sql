-- ============================================================
-- UniSwap SQL Server initialisation script (T-SQL)
-- Equivalent to backend/database/init_db.sql (MySQL version)
-- Run this ONCE on an existing SQL Server instance, OR let
-- EF Core Migrations create the schema automatically.
-- ============================================================

-- 1. BẢNG NGƯỜI DÙNG (USERS)
CREATE TABLE users (
    id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    email           NVARCHAR(255) UNIQUE NOT NULL,
    name            NVARCHAR(255) NOT NULL,
    role            NVARCHAR(20)  NOT NULL DEFAULT 'client'
                        CONSTRAINT CK_users_role CHECK (role IN ('client','admin')),
    age             INT NULL,
    status          NVARCHAR(255) NULL,
    avatar          NVARCHAR(MAX) NULL,
    rating          DECIMAL(3,2)  NOT NULL DEFAULT 0.00,
    total_reviews   INT           NOT NULL DEFAULT 0,
    credits_earned  DECIMAL(10,2) NOT NULL DEFAULT 5.00,
    credits_spent   DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    skills_offered  NVARCHAR(MAX) NULL,  -- stored as JSON string
    skills_needed   NVARCHAR(MAX) NULL,  -- stored as JSON string
    bio             NVARCHAR(MAX) NULL,
    is_verified     BIT           NOT NULL DEFAULT 0,
    password_hash   NVARCHAR(255) NOT NULL
                        DEFAULT '$2b$10$vI8aWBnW3fID.ZQ4/zo1G.q1lRps.9cGLcZEiGDMVr5yUP1KUOYTa',
    created_at      DATETIME2     NOT NULL DEFAULT GETDATE()
);

-- 2. BẢNG DỊCH VỤ / BÀI ĐĂNG (SERVICES)
CREATE TABLE services (
    id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    user_id          INT NOT NULL,
    title            NVARCHAR(255)  NOT NULL,
    description      NVARCHAR(MAX)  NULL,
    category         NVARCHAR(100)  NULL,
    credits_per_hour DECIMAL(10,2)  NOT NULL,
    duration         DECIMAL(5,2)   NOT NULL,
    total_credits    DECIMAL(10,2)  NOT NULL,
    image            NVARCHAR(MAX)  NULL,
    created_at       DATETIME2      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_services_users FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

-- 3. BẢNG ĐẶT LỊCH / GIAO DỊCH (BOOKINGS)
CREATE TABLE bookings (
    id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    service_id       INT NOT NULL,
    provider_id      INT NOT NULL,
    requester_id     INT NOT NULL,
    status           NVARCHAR(20)   NOT NULL DEFAULT 'pending'
                         CONSTRAINT CK_bookings_status CHECK (status IN ('pending','confirmed','completed','cancelled')),
    scheduled_date   DATETIME2      NOT NULL,
    message          NVARCHAR(MAX)  NULL,
    credits_amount   DECIMAL(10,2)  NOT NULL,
    credits_settled  BIT            NOT NULL DEFAULT 0,
    created_at       DATETIME2      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_bookings_services  FOREIGN KEY (service_id)   REFERENCES services(id) ON DELETE CASCADE,
    CONSTRAINT FK_bookings_provider  FOREIGN KEY (provider_id)  REFERENCES users(id),
    CONSTRAINT FK_bookings_requester FOREIGN KEY (requester_id) REFERENCES users(id)
);

-- 4. BẢNG ĐÁNH GIÁ (REVIEWS)
CREATE TABLE reviews (
    id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    booking_id       INT NOT NULL,
    reviewer_id      INT NOT NULL,
    reviewed_user_id INT NOT NULL,
    rating           INT NOT NULL CONSTRAINT CK_reviews_rating CHECK (rating >= 1 AND rating <= 5),
    comment          NVARCHAR(MAX) NULL,
    created_at       DATETIME2     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_reviews_bookings      FOREIGN KEY (booking_id)       REFERENCES bookings(id) ON DELETE CASCADE,
    CONSTRAINT FK_reviews_reviewer      FOREIGN KEY (reviewer_id)      REFERENCES users(id),
    CONSTRAINT FK_reviews_reviewed_user FOREIGN KEY (reviewed_user_id) REFERENCES users(id)
);

-- 5. BẢNG BÁO CÁO (REPORTS)
CREATE TABLE reports (
    id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    booking_id       INT NOT NULL,
    reporter_id      INT NOT NULL,
    reported_user_id INT NOT NULL,
    reason           NVARCHAR(50)  NOT NULL,
    detail           NVARCHAR(MAX) NOT NULL,
    status           NVARCHAR(20)  NOT NULL DEFAULT 'pending'
                         CONSTRAINT CK_reports_status CHECK (status IN ('pending','reviewed','resolved')),
    created_at       DATETIME2     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_reports_bookings      FOREIGN KEY (booking_id)       REFERENCES bookings(id),
    CONSTRAINT FK_reports_reporter      FOREIGN KEY (reporter_id)      REFERENCES users(id),
    CONSTRAINT FK_reports_reported_user FOREIGN KEY (reported_user_id) REFERENCES users(id)
);

-- ============================================================
-- MOCK DATA (mirrors backend/database/init_db.sql)
-- NOTE: Change 'tai.au.cit23@eiu.edu.vn' admin INSERT if needed
-- ============================================================

INSERT INTO users (email, name, role, age, status, avatar, rating, total_reviews, credits_earned, credits_spent, skills_offered, skills_needed, bio, is_verified) VALUES
('tai.au.cit23@eiu.edu.vn',  N'Âu Dương Tài',  'admin',  21, N'Tech Lead / Architect', 'https://ui-avatars.com/api/?name=Au+Duong+Tai&background=0D8ABC&color=fff', 5.0, 99, 999.00, 0.00, N'["System Architecture","React","Node.js","MySQL"]', N'[]', N'System Administrator of UniSwap. I hold the ultimate power.', 1),
('mai.nguyen@eiu.edu.vn',    N'Mai Nguyen',     'client', 19, N'1st-year Psychology student', 'https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=400&h=400&fit=crop', 4.8, 12, 8.00, 6.00, N'["English Conversation","Note-taking","Study Scheduling","Social Media"]', N'["Statistics Tutoring","Excel Help","Research Methods","SPSS"]', N'I don''t need charity — I just need a fair way to trade what I can do for what I need.', 1),
('daniel.tran@eiu.edu.vn',   N'Daniel Tran',    'client', 22, N'4th-year Computer Science student', 'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400&h=400&fit=crop', 4.9, 28, 45.00, 12.00, N'["Web Development","Programming Tutoring","Laptop Repair","Graphic Design"]', N'["Language Tutoring","Photography","Public Speaking"]', N'I love helping people — I just want my time to finally count for something.', 1),
('sarah.chen@eiu.edu.vn',    N'Sarah Chen',     'client', 21, N'3rd-year Statistics student', 'https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400&h=400&fit=crop', 4.7, 18, 24.00, 20.00, N'["Statistics Tutoring","Excel Advanced","SPSS Training","Data Analysis"]', N'["Web Design","Video Editing","Photography"]', N'Stats doesn''t have to be scary! Let me help you understand it.', 1),
('alex.kim@eiu.edu.vn',      N'Alex Kim',       'client', 20, N'2nd-year Business student', 'https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400&h=400&fit=crop', 4.6, 15, 18.00, 15.00, N'["PowerPoint Design","Presentation Skills","Excel Basics","Resume Writing"]', N'["Math Tutoring","Programming Basics","Fitness Coaching"]', N'Making presentations that actually look professional.', 1);

INSERT INTO services (user_id, title, description, category, credits_per_hour, duration, total_credits, image) VALUES
(3, N'Web Development Tutoring - React & HTML/CSS', N'Learn to build modern websites with React. Perfect for beginners! I''ll help you understand the fundamentals and build your first project.', N'Tech & Programming', 2.00, 1.50, 3.00, 'https://images.unsplash.com/photo-1498050108023-c5249f4df085?w=800&h=400&fit=crop'),
(4, N'Statistics & Research Methods Tutoring', N'Struggling with stats? I can help you understand concepts, work through problems, and prepare for exams. SPSS and Excel included.', N'Academic Tutoring', 2.00, 1.00, 2.00, 'https://images.unsplash.com/photo-1551288049-bebda4e38f71?w=800&h=400&fit=crop'),
(3, N'Laptop & Software Troubleshooting', N'Computer problems? Software issues? I can help diagnose and fix most common problems. Quick and reliable service.', N'Tech & Programming', 2.00, 1.00, 2.00, 'https://images.unsplash.com/photo-1588872657578-7efd1f1555ed?w=800&h=400&fit=crop'),
(5, N'PowerPoint & Presentation Design', N'Make your presentations stand out! I''ll help you create professional slides and improve your delivery skills.', N'Design & Creative', 1.50, 1.00, 1.50, 'https://images.unsplash.com/photo-1557804506-669a67965ba0?w=800&h=400&fit=crop'),
(2, N'English Conversation Practice', N'Practice your English speaking skills in a friendly, judgment-free environment. Great for building confidence!', N'Language', 1.00, 1.00, 1.00, 'https://images.unsplash.com/photo-1543109740-4bdb38fda756?w=800&h=400&fit=crop'),
(4, N'Excel Advanced Functions & Data Analysis', N'Master Excel formulas, pivot tables, and data visualization. Perfect for business and research students.', N'Tech & Programming', 2.00, 1.50, 3.00, 'https://images.unsplash.com/photo-1460925895917-afdab827c52f?w=800&h=400&fit=crop'),
(5, N'Resume & Cover Letter Writing', N'Get your resume noticed by employers. I''ll help you craft a professional CV and compelling cover letter.', N'Career & Professional', 1.50, 1.00, 1.50, 'https://images.unsplash.com/photo-1586281380349-632531db7ed4?w=800&h=400&fit=crop'),
(3, N'Graphic Design with Figma & Canva', N'Learn to create stunning graphics for social media, presentations, and projects. Beginner-friendly!', N'Design & Creative', 2.00, 1.00, 2.00, 'https://images.unsplash.com/photo-1561070791-2526d30994b5?w=800&h=400&fit=crop');

INSERT INTO bookings (service_id, provider_id, requester_id, status, scheduled_date, message, credits_amount, credits_settled, created_at) VALUES
(2, 4, 2, 'confirmed', '2026-02-05 14:00:00', N'Hi! I really need help with understanding hypothesis testing and p-values for my upcoming exam.', 2.00, 0, '2026-01-28 10:00:00'),
(5, 2, 3, 'completed', '2026-01-29 16:00:00', N'I want to improve my English speaking for an upcoming presentation.', 1.00, 1, '2026-01-27 09:00:00'),
(5, 2, 4, 'completed', '2026-01-26 15:00:00', N'Need help preparing for an English interview.', 1.00, 1, '2026-01-24 11:00:00');

INSERT INTO reviews (booking_id, reviewer_id, reviewed_user_id, rating, comment, created_at) VALUES
(2, 3, 2, 5, N'Mai was super patient and helpful! Really improved my confidence in speaking English. Highly recommend!', '2026-01-29 18:00:00'),
(3, 4, 2, 5, N'Very friendly and encouraging. Great conversation practice!', '2026-01-26 17:00:00');
