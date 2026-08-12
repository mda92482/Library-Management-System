INSERT INTO [Users] (LastName, FirstName, Email, MemberNumber) VALUES 
('Alther-Jones', 'Martin', 'm.altherjones@email.com', 'LIB-10001'),
('Smith', 'Sarah', 'ssmith88@email.com', 'LIB-10002'),
('Smith', 'Sarah', 'sarah.smith.alt@email.com', 'LIB-10003'), -- Name Collision Test
('Johnson', 'James', 'jjohnson@email.com', 'LIB-10004'),
('Williams', 'Emily', 'emily.w@email.com', 'LIB-10005'),
('Brown', 'Michael', 'mbrown@email.com', 'LIB-10006'),
('Jones', 'Jessica', 'jjones.dev@email.com', 'LIB-10007'),
('Garcia', 'Robert', 'r.garcia@email.com', 'LIB-10008'),
('Miller', 'Linda', 'linda.miller@email.com', 'LIB-10009'),
('Davis', 'William', 'wdavis@email.com', 'LIB-10010'),
('Rodriguez', 'Elizabeth', 'erodriguez@email.com', 'LIB-10011'),
('Martinez', 'David', 'dmartinez@email.com', 'LIB-10012');

INSERT INTO [Users] (LastName, FirstName, Email, MemberNumber, IsActive) VALUES 
('Hernandez', 'Barbara', 'b.hernandez@email.com', 'LIB-10013',0),
('Lopez', 'Richard', 'rlopez@email.com', 'LIB-10014',0),
('Gonzalez', 'Susan', 'sgonzalez@email.com', 'LIB-10015',0),
('Wilson', 'Joseph', 'jwilson@email.com', 'LIB-10016',0),
('Anderson', 'Margaret', 'm.anderson@email.com', 'LIB-10017',0),
('Thomas', 'Thomas', 't.thomas@email.com', 'LIB-10018',0),
('Taylor', 'Dorothy', 'dtaylor@email.com', 'LIB-10019',0),
('Moore', 'Charles', 'cmoore@email.com', 'LIB-10020',0);

INSERT INTO [Authors] (LastName, FirstName) VALUES 
('Asimov', 'Isaac'), ('Austen', 'Jane'), ('Bradbury', 'Ray'), 
('Butler', 'Octavia'), ('Christie', 'Agatha'), ('King', 'Stephen'), 
('Le Guin', 'Ursula'), ('Orwell', 'George'), ('Tolkien', 'J.R.R.'), 
('Vuong', 'Ocean');

INSERT INTO [Books] (Title, AuthorID, GenreID) VALUES 
('Foundation', 1, 1), ('Pride and Prejudice', 2, 4), 
('The Martian Chronicles', 3, 1), ('Kindred', 4, 1), 
('Murder on the Orient Express', 5, 3), ('The Shining', 6, 5), 
('A Wizard of Earthsea', 7, 2), ('1984', 8, 1), 
('The Hobbit', 9, 2), ('On Earth We''re Briefly Gorgeous', 10, 4),
('I, Robot', 1, 1), ('Emma', 2, 4), ('Fahrenheit 451', 3, 1), 
('Parable of the Sower', 4, 1), ('The Stand', 6, 5);