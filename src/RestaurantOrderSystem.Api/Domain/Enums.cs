namespace RestaurantOrderSystem.Api.Domain;

public enum UserRole { Admin, Waiter, Cook, Cashier }              // what each staff member is allowed to do
public enum OrderStatus { Open, Billed, Cancelled }                // the lifecycle of a whole order
public enum OrderItemStatus { Pending, Preparing, Ready, Served }  // the kitchen workflow for each dish
public enum PaymentMethod { Cash, Card }