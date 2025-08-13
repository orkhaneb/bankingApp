namespace Transaction.Constants
{
    public static class Messages
    {
        //success
        public const string TopUpDone = "Balans artırıldı.";
        public const string PurchaseDone = "Ödəniş tamamlandı.";
        public const string RefundDone = "Refund tamamlandı.";
        public const string TransactionsListed = "Əməliyyatlar siyahılandı.";


        //valid
        public const string AmountInvalid = "Məbləğ düzgün deyil.";
        public const string PurchaseIdInvalid = "PurchaseId düzgün deyil.";


        //business
        public const string CustomerNotFound = "Müştəri tapılmadı.";
        public const string CustomerReadFailed = "Müştəri məlumatı oxuna bilmədi.";
        public const string BalanceUpdateFailed = "Balans yenilənmədi.";
        public const string BalanceInsufficient = "Balans kifayət deyil.";
        public const string RefundOnlyOwnPurchase = "Refund yalnız öz Purchase əməliyyatınıza edilə bilər.";
        public const string RefundExceedsOriginal = "Refund məbləği orijinal məbləği keçə bilməz.";

        //auth
        public const string TokenError = "Token xətası.";
        public const string CustomerCheckFailed = "Müştəri yoxlaması uğursuz oldu.";
    }
}
