-- Run this query in MySQL Workbench to list the accounts and initial passwords.
-- Student and lecturer passwords are reconstructed from the initial-password rules.
-- The Admin password is hashed and cannot be recovered; replace the placeholder manually.

SELECT
    u.Username,
    CASE
        WHEN u.Role = 'Student' THEN CONCAT('SV!', u.Username, '!26')
        WHEN u.Role = 'Lecturer' THEN CONCAT('GV!', u.Username, '!26')
        WHEN u.Role = 'Admin' THEN '[Enter the Admin password you chose]'
        ELSE '[Password rule not defined]'
    END AS InitialPassword,
    u.Role
FROM users AS u
ORDER BY FIELD(u.Role, 'Admin', 'Lecturer', 'Student'), u.Username;
