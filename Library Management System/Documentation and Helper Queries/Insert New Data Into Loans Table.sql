INSERT INTO [Loans] (UserID, BookID, CheckoutDate, DueDate, CheckinDate) VALUES 
-- OVERDUE (Should show up in Red in your UI and in your Overdue View)
(1, 1, DATEADD(day, -20, GETDATE()), DATEADD(day, -6, GETDATE()), NULL), -- Martin has Foundation
(2, 5, DATEADD(day, -20, GETDATE()), DATEADD(day, -6, GETDATE()), NULL), -- Sarah has Murder on Orient Express
(10, 15, DATEADD(day, -20, GETDATE()), DATEADD(day, -6, GETDATE()), NULL), -- David has The Stand

-- ACTIVE (Should show up in Green)
(3, 8, DATEADD(day, -2, GETDATE()), DATEADD(day, 12, GETDATE()), NULL),  -- Sarah (Alt) has 1984
(15, 2, DATEADD(day, -1, GETDATE()), DATEADD(day, 13, GETDATE()), NULL), -- Susan has Pride & Prejudice
(7, 9, DATEADD(day, -3, GETDATE()), DATEADD(day, 11, GETDATE()), NULL),  -- Jessica has The Hobbit

-- RETURNED (Historical data)
(5, 12, '2026-01-05', '2026-01-19', '2026-01-18'),
(12, 3, '2026-01-10', '2026-01-24', '2026-01-20'),
(20, 7, '2026-01-15', '2026-01-29', '2026-01-29');

PRINT 'Loans table populated. Test your views now!';