using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.DataProtection;

namespace _8bits.Models
{
    public class Payment
    {
        private IDataProtector? _protector;         //uses dataprotection library to encrpyt/decrypt. 

        public Payment()
        {
        }

        public Payment(IDataProtectionProvider dataProtectionProvider)
        {
            _protector = dataProtectionProvider.CreateProtector("PaymentProtector");
        }

        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        [NotMapped]
        [Required(ErrorMessage = "Card number is required.")]                           //seperates secured fields into encrpyted and decrpyted.
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Card number is invalid")]
        public string UnencryptedCardNumber { get; set; } = string.Empty;

        [NotMapped]
        [Required(ErrorMessage = "CVC is required.")]
        [RegularExpression(@"^\d{3}$", ErrorMessage = "CVC is invalid")]
        public string UnencryptedCvc { get; set; } = string.Empty;

        public string CardNumber { get; private set; } = string.Empty;

        public string Cvc { get; private set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Payment address is required.")]
        public string PaymentAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expiration month is required.")]
        [RegularExpression(@"^(0[1-9]|1[0-2])$", ErrorMessage = "Expiration month must be in the format MM.")]
        public string ExpirationMonth { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expiration year is required.")]
        [RegularExpression(@"^\d{2}$", ErrorMessage = "Expiration year must be in the format YY.")]
        public string ExpirationYear { get; set; } = string.Empty;

        public void EncryptDetails()            //method to encrpyt.
        {
            if (_protector == null)
                throw new InvalidOperationException("Data protector is not initialized.");

            if (!string.IsNullOrEmpty(UnencryptedCardNumber))
            {
                CardNumber = _protector.Protect(UnencryptedCardNumber);
            }

            if (!string.IsNullOrEmpty(UnencryptedCvc))
            {
                Cvc = _protector.Protect(UnencryptedCvc);
            }
        }

        public (string CardNumber, string Cvc) DecryptDetails()  //method to decrypt.
        {
            if (_protector == null)
                throw new InvalidOperationException("Data protector is not initialized.");

            return (_protector.Unprotect(CardNumber), _protector.Unprotect(Cvc));

        }

        public void ClearData()         //method to clear fields.
        {
            CardNumber = string.Empty;
            Cvc = string.Empty;
        }
        public void InitializeProtector(IDataProtectionProvider dataProtectionProvider)
        {
            _protector = dataProtectionProvider.CreateProtector("PaymentProtector");
        }

    }
}
