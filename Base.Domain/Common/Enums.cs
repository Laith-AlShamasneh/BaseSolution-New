namespace Base.Domain.Common;

public enum Language : byte
{
    En = 1,
    Ar = 2
}
public enum Gender : byte
{
    Male = 1,
    Female = 2
}
public enum UserType : byte
{
    Student = 1,
    Teacher = 2,
    SchoolAdmin = 3,
    DistrictAdmin = 4,
    SystemAdmin = 5
}
public enum ProviderType : byte
{
    Internal = 1,
    Google = 2,
    Apple = 3
}
public enum OtpStatus : byte
{
    Pending = 1,
    Verified = 2,
    Expired = 3,
    Failed = 4
}

public enum OutboxStatus
{
    Pending = 0,
    Processed = 1,
    Failed = 2
}