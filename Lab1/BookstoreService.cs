using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    public static class BookstoreService
    {
        public struct PaymentResult
        {
            public string message;
            public double difference; // решта або нестача
        }

        public static PaymentResult processPayment(double bookPrice, double moneyPaid)
        {
            PaymentResult result;

            if (moneyPaid == bookPrice)
            {
                result.message = "Дякую!";
                result.difference = 0;
            }
            else if (moneyPaid > bookPrice)
            {
                result.message = "Візьміть решту";
                result.difference = moneyPaid - bookPrice;
            }
            else
            {
                result.message = "Недостатньо коштів";
                result.difference = bookPrice - moneyPaid;
            }

            return result;
        }
    }
}

