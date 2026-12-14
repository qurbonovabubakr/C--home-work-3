// 1)
// class BankAccount(string owner, string number, int balance, string type)
// {
//     public string Owner = owner, Number = number, Type = type;
//     public int Balance = balance;

//     public void Deposit(int sum)
//     {
//         Balance += sum;
//         Console.WriteLine($"{Owner} пополнил счёт на {sum}. Новый баланс: {Balance}");
//     }

//     public void Withdraw(int sum)
//     {
//         if (sum > Balance) Console.WriteLine("Недостаточно средств");
//         else Console.WriteLine($"{Owner} снял {sum}. Новый баланс: {Balance -= sum}");
//     }

//     public void TransferTo(BankAccount to, int sum)
//     {
//         if (sum > Balance) Console.WriteLine("Недостаточно средств");
//         else
//         {
//             Balance -= sum;
//             to.Balance += sum;
//             Console.WriteLine($"Перевод: {sum} от {Owner} к {to.Owner}. Баланс: {Owner} - {Balance}, {to.Owner} - {to.Balance}");
//         }
//     }

//     public void Show() => Console.WriteLine($"{Owner} | {Type} | {Balance}");
// }


// 2)
// var p1 = new Product("Ноутбук", 50000, 5);
// var p2 = new Product("Мышка", 1200, 15);
// var p3 = new Product("Книга", 800, 20);
// var p4 = new Product("Футболка", 1500, 10);
// var p5 = new Product("Чайник", 2500, 8);

// var products = new List<Product> { p1, p2, p3, p4, p5 };
// foreach (var p in products)
//     Console.WriteLine($"{p.Name} - {p.Price}");

// var items = new Dictionary<Product, int>
// {
//     { p1, 1 },
//     { p3, 2 },
//     { p2, 1 }
// };

// items.Remove(p2);

// decimal total = 0;
// Console.WriteLine("Чек:");
// foreach (var item in items)
// {
//     decimal sum = item.Key.Price * item.Value;
//     total += sum;
//     Console.WriteLine($"{item.Value} x {item.Key.Name} - {sum}");
// }
// Console.WriteLine($"Общая сумма: {total}");


// 3)
// var route = new BusRoute();
// route.SetRouteName("37", 4);
// route.AddStop("Центр");
// route.AddStop("Базар");
// route.AddStop("Университет");
// route.AddStop("Вокзал");
// route.AddStop("Парк");

// route.AddStop("Аэропорт");

// Console.WriteLine($"Общее время маршрута: {route.GetTotalTime()} минут");
// Console.WriteLine($"Следующая остановка: {route.GetNextStop("Базар")}");

// route.RemoveStop("Вокзал");
// route.PrintRoute();


// 4)
// var hotel = new Hotel();
// hotel.AddRoom(new Room(101, "Стандарт", 1200));
// hotel.AddRoom(new Room(102, "Люкс", 2500));
// hotel.AddRoom(new Room(103, "Эконом", 800));
// hotel.AddRoom(new Room(104, "Стандарт", 1300));
// hotel.AddRoom(new Room(105, "Семейный", 2000));
// hotel.AddRoom(new Room(106, "Президентский", 4500));

// hotel.BookRoom(101);
// hotel.BookRoom(102);
// hotel.BookRoom(105);

// Console.WriteLine("Занятые комнаты:");
// foreach (var r in hotel.Rooms)
//     if (r.IsBooked) Console.WriteLine($"{r.Number} - {r.Type} ({r.Price})");

// hotel.CancelBooking(102);

// Console.WriteLine("Доступные комнаты:");
// foreach (var r in hotel.ShowAvailableRooms())
//     Console.WriteLine($"{r.Number} - {r.Type} ({r.Price})");

// Console.WriteLine($"Общий доход от бронирования: {hotel.TotalBookedIncome()}");


// 5)
// var m1 = new Movie();
// m1.SetMovieName("Интерстеллар", "Фантастика", 180, 0);
// var m2 = new Movie();
// m2.SetMovieName("Iron Man", "Фантастика", 120, 0);
// var m3 = new Movie();
// m3.SetMovieName("Зеленая миля", "Драма", 189, 0);
// var m4 = new Movie();
// m4.SetMovieName("Один дома", "Комедия", 103, 0);
// var m5 = new Movie();
// m5.SetMovieName("Джон Уик", "Боевик", 101, 0);

// var user = new User("Самира");
// user.WatchMovie(m1);
// user.WatchMovie(m3);
// user.WatchMovie(m4);

// user.RateMovie(m1, 9);
// user.RateMovie(m3, 10);
// user.RateMovie(m4, 8);

// foreach (var m in user.GetWatchHistory())
//     Console.WriteLine($"{m.Title} ({m.Genre}) - {m.Rating}");

// Console.WriteLine($"Средний рейтинг: {user.GetAverageRating()}");


// 6)
// var p = new Person
// {
//     FirstName = "Shahrom",
//     LastName = "Sharipov",
//     Age = 26,
//     Address = "Dushanbe"
// };

// Console.WriteLine($"My name is {p.GetFullName()}");
// Console.WriteLine($"My birth year is {p.GetBirthYear()}.");


// 7)
// var rect = new Rectangle { Width = 7, Height = 5 };
// Console.WriteLine($"Area = {rect.GetArea()}");

// rect.Width = 10;
// rect.Height = 4;
// Console.WriteLine($"Area = {rect.GetArea()}");


// 8)
// Student[] students =
// [
//     new() { Name = "Shahrom Sharipov", GradeLevel = 9, Scores = [80, 80, 80] },
//     new() { Name = "Abdulloh Abdulloev", GradeLevel = 10, Scores = [65, 65, 65] },
//     new() { Name = "Nurullo Sulaymonov", GradeLevel = 11, Scores = [95, 95, 95] },
//     new() { Name = "Alijoni Zabiri", GradeLevel = 12, Scores = [90, 90, 90] },
//     new() { Name = "Olimjon Tojiev", GradeLevel = 9, Scores = [85, 85, 85] }
// ];

// for (int i = 0; i < students.Length; i++)
// {
//     var s = students[i];
//     double avg = s.GetAverage();
//     if (avg > 85)
//         Console.WriteLine($"Congratulations {s.Name} on achieving above average scores ({avg:F1}) in grade {s.GradeLevel}!\nKeep up the good work!\n");
//     else if (avg < 70)
//         Console.WriteLine($"{s.Name}, if you're having difficulties with your studies, don't hesitate to seek help. Your current average score is {avg:F1} in grade {s.GradeLevel}.\n");
//     else
//         Console.WriteLine($"Congratulations {s.Name} on achieving an average score of {avg:F1} in grade {s.GradeLevel}!\nKeep working hard for even better results!\n");
// }


// 9)
// Car myCar = new Car("Toyota", "Camry", 2022);

// Console.WriteLine($"Make: {myCar.Make}");
// Console.WriteLine($"Model: {myCar.Model}");
// Console.WriteLine($"Year: {myCar.Year}");
// Console.WriteLine($"Mileage: {myCar.Mileage} miles");
// Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");

// myCar.Drive(100);

// myCar.AddFuel(10);

// Console.WriteLine("\nAfter the trip and refueling:");
// Console.WriteLine($"Mileage: {myCar.Mileage} miles");
// Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");