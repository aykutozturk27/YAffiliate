namespace YAffiliate.Domain.Concrete.Common
{
    public class RecaptchaResponse
    {
        public bool Success { get; set; }
        public float Score { get; set; }
        public string[] ErrorCodes { get; set; }
    }
}
