// 1)
// var acc1 = new BankAccount("Али", "111", 15000, "Сберегательный");
// var acc2 = new BankAccount("Мунира", "222", 5000, "Текущий");
// var acc3 = new BankAccount("Рустам", "333", 2000, "Бизнес");

// acc1.Deposit(2000);

// acc3.Withdraw(3000);
// acc3.Withdraw(1000);

// acc1.TransferTo(acc2, 7000);

// acc1.Show();
// acc2.Show();
// acc3.Show();


// 2)
// class Product(string name, decimal price, int stock)
// {
//     public string Name = name;
//     public decimal Price = price;
//     public int Stock = stock;
// }


// 3)
// class BusRoute
// {
//     public string RouteNumber = "";
//     public List<string> Stops = new();
//     public int TimeBetweenStops;

//     public void SetRouteName(string routename, int stops)
//     {
//         RouteNumber = routename;
//         TimeBetweenStops = stops;
//     }

//     public void AddStop(string stop) => Stops.Add(stop);

//     public int GetTotalTime() => Stops.Count > 1 ? (Stops.Count - 1) * TimeBetweenStops : 0;

//     public string GetNextStop(string currentStop)
//     {
//         int i = Stops.IndexOf(currentStop);
//         if (i >= 0 && i < Stops.Count - 1) return Stops[i + 1];
//         return "Конечная";
//     }

//     public void RemoveStop(string stop) => Stops.Remove(stop);

//     public void PrintRoute() => Console.WriteLine($"Маршрут №{RouteNumber}: {string.Join(" -> ", Stops)}");
// }


// 4)
// class Room(int number, string type, double price)
// {
//     public int Number = number;
//     public string Type = type;
//     public double Price = price;
//     public bool IsBooked;
// }

// class Hotel
// {
//     public List<Room> Rooms = new();

//     public void AddRoom(Room room) => Rooms.Add(room);

//     public void BookRoom(int number)
//     {
//         var room = Rooms.Find(r => r.Number == number);
//         if (room != null && !room.IsBooked)
//         {
//             room.IsBooked = true;
//             Console.WriteLine($"Комната {number} успешно забронирована");
//         }
//     }

//     public void CancelBooking(int number)
//     {
//         var room = Rooms.Find(r => r.Number == number);
//         if (room != null) room.IsBooked = false;
//     }

//     public List<Room> ShowAvailableRooms() => Rooms.FindAll(r => !r.IsBooked);

//     public double TotalBookedIncome()
//     {
//         double total = 0;
//         foreach (var room in Rooms)
//             if (room.IsBooked) total += room.Price;
//         return total;
//     }
// }


// 5)
// class Movie
// {
//     public string Title = "";
//     public string Genre = "";
//     public int Duration;
//     public double Rating;

//     public void SetMovieName(string title, string genre, int duration, double rating)
//     {
//         Title = title;
//         Genre = genre;
//         Duration = duration;
//         Rating = rating;
//     }
// }

// class User(string name)
// {
//     public string Name = name;
//     public List<Movie> WatchedMovies = new();

//     public void WatchMovie(Movie movie) => WatchedMovies.Add(movie);

//     public List<Movie> GetWatchHistory() => WatchedMovies;

//     public void RateMovie(Movie movie, double rating) => movie.Rating = rating;

//     public List<Movie> RecommendByGenre(string genre) => WatchedMovies.FindAll(m => m.Genre == genre);

//     public double GetAverageRating()
//     {
//         if (WatchedMovies.Count == 0) return 0;
//         double sum = 0;
//         foreach (var m in WatchedMovies)
//             sum += m.Rating;
//         return sum / WatchedMovies.Count;
//     }
// }


// 6)
// class Person
// {
//     public string FirstName = "";
//     public string LastName = "";
//     public int Age;
//     public string Address = "";

//     public string GetFullName() => $"{FirstName} {LastName}";

//     public int GetBirthYear() => DateTime.Now.Year - Age;
// }


// 7)
// class Rectangle
// {
//     public double Width;
//     public double Height;

//     public double GetArea() => Width * Height;
// }


// 8)
// class Student
// {
//     public string Name = "";
//     public int GradeLevel;
//     public int[] Scores = [];

//     public double GetAverage()
//     {
//         double sum = 0;
//         for (int i = 0; i < Scores.Length; i++)
//             sum += Scores[i];
//         return sum / Scores.Length;
//     }
// }


// 9)
// class Car(string make, string model, int year)
// {
//     public string Make = make;
//     public string Model = model;
//     public int Year = year;
//     public double Mileage = 0;
//     public double Fuel = 0;

//     public void Drive(double miles)
//     {
//         if (Fuel < miles / 20)
//         {
//             Console.WriteLine("Not enough fuel. Please refuel.");
//             return;
//         }

//         Fuel -= miles / 20;
//         Mileage += miles;
//         Console.WriteLine($"You have driven {miles} miles. Current mileage: {Mileage} miles. Remaining fuel: {Fuel} gallons.");
//     }

//     public void AddFuel(double gallons)
//     {
//         Fuel += gallons;
//         Console.WriteLine($"Added {gallons} gallons of fuel. Current fuel level: {Fuel} gallons.");
//     }
// }
