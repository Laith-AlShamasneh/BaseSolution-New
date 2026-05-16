namespace Base.Application.Common.Constants;

public sealed record SystemMessage(
    string En,
    string Ar
);

public static class SystemMessages
{
    public static class General
    {
        public static readonly SystemMessage Success = new(
            "Operation completed successfully.",
            "تمت العملية بنجاح.");

        public static readonly SystemMessage ServerError = new(
            "An unexpected error occurred.",
            "حدث خطأ غير متوقع.");

        public static readonly SystemMessage ValidationError = new(
            "Validation failed.",
            "فشل التحقق من صحة البيانات.");

        public static readonly SystemMessage Unauthorized = new(
            "Unauthorized access.",
            "غير مصرح بالوصول.");

        public static readonly SystemMessage Forbidden = new(
            "Access denied.",
            "تم رفض الوصول.");

        public static readonly SystemMessage NotFound = new(
            "Resource not found.",
            "العنصر غير موجود.");
    }

    public static class Authentication
    {
        public static readonly SystemMessage RegisterSuccess = new(
            "Account Successfully Created.",
            "تم إنشاء الحساب بنجاح.");

        public static readonly SystemMessage InvalidCredentials = new(
            "Invalid email or password.",
            "البريد الإلكتروني أو كلمة المرور غير صحيحة.");

        public static readonly SystemMessage EmailAlreadyExists = new(
            "Email already exists.",
            "البريد الإلكتروني مستخدم مسبقاً.");

        public static readonly SystemMessage UserNotFound = new(
            "User not found.",
            "المستخدم غير موجود.");

        public static readonly SystemMessage InvalidExternalToken = new(
            "Invalid external authentication token.",
            "رمز تسجيل الدخول الخارجي غير صالح.");

        public static readonly SystemMessage AccountDisabled = new(
            "This account is disabled.",
            "هذا الحساب معطل.");

        public static readonly SystemMessage OtpExpired = new(
            "OTP has expired.",
            "انتهت صلاحية رمز التحقق.");
    }

    public static class File
    {
        public static readonly SystemMessage InvalidFileType = new(
            "Invalid file type.",
            "نوع الملف غير مدعوم.");

        public static readonly SystemMessage FileTooLarge = new(
            "File size exceeds allowed limit.",
            "حجم الملف أكبر من المسموح.");
    }
}
