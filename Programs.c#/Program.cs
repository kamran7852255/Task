//int x = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine(x + 1);

//Task 1-----------------------------------------------------
//int a = 3;
//int b = 7;

//if(a < b)
//{
//    Console.WriteLine("B boyukdur");
//} else
//{
//    Console.WriteLine("A boyukdur");
//}

//Task 2 -----------------------------------------------------


//int x = 12;

//if (x % 2 == 0)
//{
//    Console.WriteLine("Bu eded 2 e qaliqsiz bolunur");
//}
//else
//{
//    Console.WriteLine("Bu eded 2 e qaliqsiz bolumur");
//}

//Task 3 -----------------------------------------------------


//int y = 100;

//if (y >= 100)
//{
//    Console.WriteLine("Boyuk");
//}
//else
//{
//    Console.WriteLine("Kicik");
//}

//Task 4 -----------------------------------------------------

//int age = Convert.ToInt32(Console.ReadLine());

//if(age > 18)
//{
//    Console.WriteLine("Adult");
//} else
//{
//    Console.WriteLine("Child");
//}

//Task 5 -----------------------------------------------------


//int nums = Convert.ToInt32(Console.ReadLine());

//if (nums > 0)
//{
//    Console.WriteLine("Musbetdir");
//} else if(nums < 0)
//{
//    Console.WriteLine("Menfidir");
//} else {
//    Console.WriteLine("Eded ne Menfi ne Musbetdir");
//}

//Task 6 -----------------------------------------------------

//Console.WriteLine("Heftenin gununu daxil edin.");

//int day = Convert.ToInt32(Console.ReadLine());

//switch (day) {
//    case 1: Console.WriteLine("Monday");
//        break;
//    case 2:
//        Console.WriteLine("Tuesday");
//        break;
//    case 3:
//        Console.WriteLine("Wednesday");
//        break;
//    case 4:
//        Console.WriteLine("Thuesday");
//        break;
//    case 5:
//        Console.WriteLine("Friday");
//        break;
//    case 6:
//        Console.WriteLine("Saturday");
//        break;
//    case 7:
//        Console.WriteLine("Sunday");
//        break;
//    default: Console.WriteLine("invalid Day");
//        break;
//}

//Task 8 -----------------------------------------------------
//int month = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine(month);
//switch (month)
//{
//    case 1:
//    case 3:
//    case 5:
//    case 7:
//    case 8:
//    case 10:
//    case 12:
//        Console.WriteLine("31 gün");
//        break;

//    case 4:
//    case 6:
//    case 9:
//    case 11:
//        Console.WriteLine("30 gün");
//        break;

//    case 2:
//        Console.WriteLine("28 gün");
//        break;

//    default:
//        Console.WriteLine("invalid month");
//        break;
//}

//Task 9 -----------------------------------------------------

//string[] fruit = {
//    "Apple",
//    "Banana",
//    "Chery",
//    "Peach",
//    "Strawbery",
//    "Raspberry",
//    "Grape"
//};

//Task 10 -----------------------------------------------------

//string[] students = {
//    "Kamran",
//    "Ayxan",
//    "Nihat",
//    "Rasim",
//    "Kenan",
//    "Xeyal",
//    "Aytac",
//    "Rasim",
//    "Kenan",
//    "Xeyal"
//};

//Task 11 -----------------------------------------------------

//string[] students = {
//    "Kamran",
//    "Ayxan",
//    "Nihat",
//    "Rasim",
//    "Kenan",
//    "Xeyal",
//    "Aytac",
//    "Rasim",
//    "Kenan",
//    "Xeyal"
//};

//for (int i = 0;  i < students.Length; i++)
//{
//    Console.Write(students[i] + " ");
//}


//Task 12 -----------------------------------------------------

//string[] students = {
//    "Kamran",
//    "Ayxan",
//    "Nihat",
//    "Rasim",
//    "Kenan",
//    "Xeyal",
//    "Aytac",
//    "Rasim",
//    "Kenan",
//    "Xeyal"
//};


// Console.WriteLine(students[4]);

//Task 13 -----------------------------------------------------

//string[] travels = {
//    "Istanbul",
//    "Bursa",
//    "New York",
//    "Los Angles",
//    "Izmir",
//    "Berlin",
//    "Paris",
//    "Batumi",
//    "London",
//    "Las Wegas"
//};

//Task 14 -----------------------------------------------------

//int[] nums = { 20, 34, 21, 98, 45, 12, 34, 65, 11, 34, 54, 30 };

//for (int i = 0; i < nums.Length; i++)
//{
//    if (nums[i] % 3 == 0)
//    {
//        Console.WriteLine(nums[i]);
//    }
//}

//Task 15 -----------------------------------------------------

//int[] nums = { 20, 34, 21, 98, 45, 12, 34, 65, 11, 34, 54, 30 };
//Array.Sort(nums);

//int min = nums[0];
//int max = nums[11];
//Console.WriteLine(min);
//Console.WriteLine(max);
//int sum = 0;

//for (int i = 0; i < nums.Length; i++)
//{
//    sum += nums[i];
//}
//int edediOrta = sum / nums.Length;

//Console.WriteLine("EdEdi orta: " + edediOrta);
