using System;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private string normalizePaymentMethod(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Payment method is required");
            }
            return input.Trim().ToUpperInvariant();
        }

        private string normalizePlanCode(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Plan code is required");
            }
            return input.Trim().ToUpperInvariant();
        }
        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            if (seatCount <= 0)
            {
                throw new ArgumentException("Seat count must be positive");
            }
            
            string normalizedPlanCode = normalizePlanCode(planCode);
            string normalizedPaymentMethod = normalizePaymentMethod(paymentMethod); 

            var customerRepository = new CustomerRepository();
            var planRepository = new SubscriptionPlanRepository();

            var customer = customerRepository.GetById(customerId);
            var plan = planRepository.GetByCode(normalizedPlanCode);

            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
            decimal discountAmount = 0m;
            string notes = string.Empty;

            var discountBuilder = new PriceBuilder(baseAmount)
                .SeatCount(seatCount)
                .Segment(customer.Segment)
                .YearsWithCompany(customer.YearsWithCompany)
                .LoyaltyPoints(useLoyaltyPoints ? customer.LoyaltyPoints : 0)
                .SupportPlan(includePremiumSupport ? normalizedPlanCode : string.Empty)
                .PaymentType(normalizedPaymentMethod)
                .Country(customer.Country);
            
            var price = discountBuilder.build();
            var finalAmount = price.Ammount;
            notes = price.Note;
            
            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(0m, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(0m, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(0m, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
                Notes = notes.Trim(),
                GeneratedAt = DateTime.UtcNow
            };

            LegacyBillingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                LegacyBillingGateway.SendEmail(customer.Email, subject, body);
            }

            return invoice;
        }
    }
}
