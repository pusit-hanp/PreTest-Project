/* Q4: Database Design (Many-to-Many Relationship)
   Books <-> Authors (Junction Table: BookAuthors)
*/

-- 1. Books Table
CREATE TABLE Books (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Title VARCHAR(255) NOT NULL,
    ISBN VARCHAR(50),
    PublishDate DATE
);
CREATE INDEX idx_Books_Title ON Books(Title);

-- 2. Authors Table
CREATE TABLE Authors (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    PenName VARCHAR(100)
);
CREATE INDEX idx_Authors_Name ON Authors(FirstName, LastName);

-- 3. BookAuthors Table (Junction Table)
CREATE TABLE BookAuthors (
    BookId INT,
    AuthorId INT,
    PRIMARY KEY (BookId, AuthorId),
    FOREIGN KEY (BookId) REFERENCES Books(Id),
    FOREIGN KEY (AuthorId) REFERENCES Authors(Id)
);
CREATE INDEX idx_BookAuthors_AuthorId ON BookAuthors(AuthorId);