// Shared models used by all Machine Hub admin pages.
using System;
using System.Collections.Generic;

namespace MachineHub
{
    public class HubData
    {
        public AdminProfile Admin { get; set; } = new AdminProfile();
        public List<EquipmentItem> Equipment { get; set; } = new List<EquipmentItem>();
        public List<CategoryItem> Categories { get; set; } = new List<CategoryItem>();
        public List<CustomerItem> Customers { get; set; } = new List<CustomerItem>();
        public List<BookingItem> Bookings { get; set; } = new List<BookingItem>();
        public List<UserActivityItem> Activities { get; set; } = new List<UserActivityItem>();
    }

    public class UserActivityItem
    {
        public string ActivityType { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string Details { get; set; }
        public string Status { get; set; }
        public DateTime ActivityTime { get; set; }
        public string TimeText => ActivityTime.ToString("dd MMM yyyy, hh:mm tt");
    }

    public class AdminProfile
    {
        public string Name { get; set; } = "Dhruv Gohel";
        public string Email { get; set; } = "admin@machinehub.com";
        public string Phone { get; set; } = "+1 (555) 123-4567";
        public string Location { get; set; } = "HQ - Seattle";
        public string PasswordHash { get; set; }
    }

    public class CategoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; } = true;
    }

    public class EquipmentItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int CategoryId { get; set; }
        public string Location { get; set; }
        public decimal PricePerDay { get; set; }
        public string Status { get; set; } = "Available";
    }

    public class CustomerItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Company { get; set; }
        public bool Active { get; set; } = true;
    }

    public class BookingItem
    {
        public int Id { get; set; }
        public string DbId { get; set; }
        public int CustomerId { get; set; }
        public int EquipmentId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public bool Paid { get; set; }
        public DateTime? PaidOn { get; set; }
        public string PaymentMethod { get; set; }
    }
}
