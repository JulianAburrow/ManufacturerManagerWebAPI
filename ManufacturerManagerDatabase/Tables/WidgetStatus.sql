CREATE TABLE WidgetStatus (
	StatusId INT NOT NULL IDENTITY (1, 1),
	StatusName NVARCHAR(20),
	CONSTRAINT PK_WidgetStatus PRIMARY KEY (StatusId)
)