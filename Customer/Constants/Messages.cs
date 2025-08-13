namespace Customer.Constants
{
    public static class Messages
    {
     
        public const string CustomerCreated = "Müştəri yaradıldı.";
        public const string CustomerUpdated = "Müştəri yeniləndi.";
        public const string CustomerDeleted = "Müştəri silindi.";

        
        public const string CustomerNotFound = "Müştəri tapılmadı.";
        public const string CustomerAlreadyExists = "Bu istifadəçi üçün artıq müştəri mövcuddur.";
        public const string NoPermission = "İcazə yoxdur.";
        public const string NegativeBalance = "Balans mənfi ola bilməz.";
        public const string UserNotFound = "İstifadəçi tapılmadı.";
        public const string UserCheckFailed = "İstifadəçi yoxlaması uğursuz oldu.";
        public const string TokenError = "Token xətası.";

        
        public const string NameRequired = "Ad boş ola bilməz.";
        public const string NameLettersOnly = "Ad yalnız hərflərdən ibarət olmalıdır.";
        public const string SurnameRequired = "Soyad boş ola bilməz.";
        public const string SurnameLettersOnly = "Soyad yalnız hərflərdən ibarət olmalıdır.";
        public const string BirthDateRequired = "Doğum tarixi boş ola bilməz.";
        public const string MustBe18Plus = "Yaşınız 18-dən kiçik ola bilməz.";
        public const string PhoneRequired = "Telefon nömrəsi boş ola bilməz.";
        public const string PhoneFormatAz = "Telefon nömrəsi +994 ilə başlamalı və ümumi 13 simvol olmalıdır.";
    }
}
