using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Models.Enum
{
    public enum UserRole { Tenant, Manager, Owner }

    public enum MembershipStatus { Invited, Active, Removed }

    public enum BedStatus { Vacant, Occupied, Reserved, Notice }

    public enum TenancyStatus { Active, Ended, Terminated }

    public enum DepositStatus { Pending, Partial, Paid, Returned }

    public enum DocumentType { IdProof, Photo, Agreement, PoliceVerification }

    public enum InvoiceStatus { Pending, Partial, Paid, Late }

    public enum PaymentStatus { Pending, Completed, Failed }

    public enum PaymentMethod { UPI, Card, NetBanking, Cash }

    public enum ComplaintStatus { New, InProgress, Done }

    public enum NotificationChannel { Push, Sms, Whatsapp }

    public enum MealType { Breakfast, Lunch, Dinner }
}
