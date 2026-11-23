 abstract class Person
    {
      private string _name = "";
      private string _email = "";
      private string _password = "";

      public string Name
      {
          get { return _name; }
          set
          {
              if (string.IsNullOrWhiteSpace(value))
              {
                    Console.WriteLine("Ad boş ola bilməz.");
                    return;
              }

              if (value.Length < 3)
              {
                    Console.WriteLine("Ad ən azı 3 hərfdən ibarət olmalıdır.");
                    return;
              }

              foreach (char c in value)
              {
                    if (!char.IsLetter(c))
                    {
                        Console.WriteLine("Ad yalnız hərflərdən ibarət olmalıdır.");
                        return;
                    }
              }

                _name = value;
            }

      }

        public string Email
        {
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Email boş ola bilməz.");
                    return;
                }

                if (value.Contains(' '))
                {
                    Console.WriteLine("Email-də boşluq olmamalıdır.");
                    return;
                }

                int atSayi = 0;
                foreach (char c in value)
                {
                    if (c == '@')
                    {
                        atSayi++;
                    }
                }

                if (atSayi != 1)
                {
                    Console.WriteLine("Email-də bir dənə '@' olmalıdır.");
                    return;
                }

                int atYeri = value.IndexOf('@');
                int noqteYeri = value.LastIndexOf('.');

                if (atYeri == 0)
                {
                    Console.WriteLine("Email '@' ilə başlaya bilməz.");
                    return;
                }

                if (noqteYeri < atYeri + 2 || noqteYeri == value.Length - 1)
                {
                    Console.WriteLine("Email düzgün formatda deyil (məs: ad@mail.com).");
                    return;
                }

                _email = value;
            }
        }

        public string Password
        {
            get { return _password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Şifrə boş ola bilməz.");
                    return;
                }

                if (value.Length < 9)
                {
                    Console.WriteLine("Şifrə ən azı 9 simvoldan ibarət olmalıdır.");
                    return;
                }

                int boyukHerf = 0;
                int reqem = 0;
                int simvol = 0;

                foreach (char c in value)
                {
                    if (c == ' ')
                    {
                        Console.WriteLine("Şifrədə boşluq olmamalıdır.");
                        return;
                    }

                    if (char.IsUpper(c))
                    {
                        boyukHerf++;
                    }
                    else if (char.IsDigit(c))
                    {
                        reqem++;
                    }
                    else if (!char.IsLetter(c))
                    {
                        simvol++;
                    }
                }

                if (boyukHerf == 0)
                {
                    Console.WriteLine("Şifrədə ən azı 1 böyük hərf olmalıdır.");
                    return;
                }

                if (reqem < 6)
                {
                    Console.WriteLine("Şifrədə ən azı 6 rəqəm olmalıdır.");
                    return;
                }

                if (simvol == 0)
                {
                    Console.WriteLine("Şifrədə ən azı 1 simvol olmalıdır (!, @, # və s.).");
                    return;
                }

                _password = value;
            }
        }

        public void Register()
        {
            Console.WriteLine("===== QEYDİYYAT =====");

            do
            {
                Console.Write("Ad: ");
                Name = Console.ReadLine();
            } while (Name == "");

            do
            {
                Console.Write("Email: ");
                Email = Console.ReadLine();
            } while (Email == "");

            do
            {
                Console.Write("Şifrə: ");
                string sifre = Console.ReadLine();

                Console.Write("Şifrəni təkrar daxil edin: ");
                string tekrar = Console.ReadLine();

                if (sifre != tekrar)
                {
                    Console.WriteLine("Şifrələr uyğun gəlmir, yenidən cəhd edin.");
                }
                else
                {
                    Password = sifre;
                }
            } while (Password == "");

            Console.WriteLine();
        }

        public abstract void ShowInfo();
        public virtual void WelcomeMessage()
        {
            Console.WriteLine("Xoş gəlmisiniz!");
        }
    }
