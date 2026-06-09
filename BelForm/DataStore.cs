using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BeltelecomApp
{
    public static class DataStore
    {
        public static List<User> Users = new List<User>();
        public static List<Client> Clients = new List<Client>();
        public static List<Service> Services = new List<Service>();
        public static List<ClientService> ClientServices = new List<ClientService>();
        public static List<Payment> Payments = new List<Payment>();

        private static int _userId = 1;
        private static int _clientId = 1;
        private static int _serviceId = 1;
        private static int _clientServiceId = 1;
        private static int _paymentId = 1;

        public static void Seed()
        {
            // оператор
            var op = new User
            {
                Id = _userId++,
                Login = "operator",
                Password = "123",
                Role = "Operator"
            };
            Users.Add(op);

            // клиент
            var clientUser = new User
            {
                Id = _userId++,
                Login = "client",
                Password = "123",
                Role = "Client"
            };
            Users.Add(clientUser);

            var client = new Client
            {
                Id = _clientId++,
                UserId = clientUser.Id,
                FullName = "Иванов Иван",
                Email = "ivanov@example.com",
                Balance = 20m
            };
            Clients.Add(client);

            // услуги
            Services.Add(new Service
            {
                Id = _serviceId++,
                Name = "Интернет 100 Мбит/с",
                Description = "Домашний интернет 100 Мбит/с",
                Price = 25m,
                Category = "Интернет",
                IsActive = true
            });

            Services.Add(new Service
            {
                Id = _serviceId++,
                Name = "Интернет 50 Мбит/с",
                Description = "Домашний интернет 50 Мбит/с",
                Price = 15m,
                Category = "Интернет",
                IsActive = true
            });

            Services.Add(new Service
            {
                Id = _serviceId++,
                Name = "IPTV базовый",
                Description = "Пакет ТВ-каналов",
                Price = 10m,
                Category = "ТВ",
                IsActive = true
            });
        }

        public static User AddClientUser(string login, string password, string fullName, string email)
        {
            if (Users.Any(u => u.Login == login))
                throw new Exception("Пользователь с таким логином уже существует");

            var user = new User
            {
                Id = _userId++,
                Login = login,
                Password = password,
                Role = "Client"
            };
            Users.Add(user);

            var client = new Client
            {
                Id = _clientId++,
                UserId = user.Id,
                FullName = fullName,
                Email = email,
                Balance = 0m
            };
            Clients.Add(client);

            return user;
        }

        public static Client GetClientByUserId(int userId)
        {
            return Clients.FirstOrDefault(c => c.UserId == userId);
        }

        public static void TopUpBalance(int clientId, decimal amount)
        {
            var client = Clients.First(c => c.Id == clientId);
            client.Balance += amount;

            Payments.Add(new Payment
            {
                Id = _paymentId++,
                ClientId = clientId,
                Amount = amount,
                PaidAt = DateTime.Now
            });
        }

        public static bool ConnectService(int clientId, int serviceId, out string error)
        {
            error = null;
            var client = Clients.First(c => c.Id == clientId);
            var service = Services.First(s => s.Id == serviceId);

            if (client.Balance < service.Price)
            {
                error = "Недостаточно средств на счёте";
                return false;
            }

            if (ClientServices.Any(cs => cs.ClientId == clientId && cs.ServiceId == serviceId))
            {
                error = "Услуга уже подключена";
                return false;
            }

            client.Balance -= service.Price;

            ClientServices.Add(new ClientService
            {
                Id = _clientServiceId++,
                ClientId = clientId,
                ServiceId = serviceId,
                ConnectedAt = DateTime.Now
            });

            return true;
        }
    }
}
