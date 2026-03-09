SELECT er.* FROM EvidenceRecords er
LEFT JOIN Complaints c ON er.ComplaintId = c.Id
WHERE c.USE ComplaintDB;

-- Seed Users
INSERT INTO dbo.Users (Username, PasswordHash, Role, OfficerID, PhoneNumber, Email, ResidentialAddress, FirstNames, Surname, IDNumber)
VALUES
    ('charge1', CONVERT(NVARCHAR(MAX), HASHBYTES('SHA1', 'password1'), 1), 'ChargeOfficer', 'OFF001', '1234567890', 'charge@example.com', '123 Officer St', 'Charge', 'Officer', '1234567890123'),
    ('captain1', CONVERT(NVARCHAR(MAX), HASHBYTES('SHA1', 'password2'), 1), 'Captain', 'CAP001', '0987654321', 'captain@example.com', '456 Captain Ave', 'Captain', 'One', '9876543210987'),
    ('complainant1', CONVERT(NVARCHAR(MAX), HASHBYTES('SHA1', 'password3'), 1), 'Complainant', NULL, '5555555555', 'complainant@example.com', '789 Complainant Rd', 'Complainant', 'One', '5555555555555');

-- Seed Complaints
INSERT INTO dbo.Complaints (ComplainantId, Description, Status)
SELECT Id, 'Sample complaint for testing', 0 FROM dbo.Users WHERE Username = 'complainant1';
INSERT INTO dbo.Complaints (ComplainantId, Description, Status)
SELECT Id, 'Another sample complaint', 1 FROM dbo.Users WHERE Username = 'complainant1';

-- Seed EvidenceRecords
INSERT INTO dbo.EvidenceRecords (ComplaintId, FilePath, FileType, UploadDate)
SELECT Id, '~/Evidence/sample.jpg', 'jpg', GETDATE() FROM dbo.Complaints WHERE Description = 'Sample complaint for testing';

-- Seed CaseFiles
INSERT INTO dbo.CaseFiles (ComplaintId, ChargeOfficerId, Details, DocketEligible)
SELECT c.Id, u.Id, 'Case file for sample complaint', 1
FROM dbo.Complaints c, dbo.Users u
WHERE c.Description = 'Sample complaint for testing' AND u.Username = 'charge1';

-- Seed Dockets
INSERT INTO dbo.Dockets (CaseFileId, Details)
SELECT Id, 'Docket for sample case file' FROM dbo.CaseFiles;