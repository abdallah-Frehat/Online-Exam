using Introduction.Family;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Introduction
{
    internal class Program
    {
        static void Main(string[] args)
        {


            try
            {
                int x = 10;
                int y = 20;
                int z = 0;

                Console.WriteLine(x / z);
            }
            catch (Exception ex)
            {
                EventLog obj = new EventLog();
                obj.Source = "Application";
                obj.WriteEntry(ex.StackTrace.ToString(),EventLogEntryType.Warning,101,1);
               // error
            }

           




            //int j = 0;
            //for (int i = 1; i < 50; i = i + 3) 
            //{
            //    do
            //    {
            //        j++;
            //        Console.WriteLine(i);
                    
            //     } while (j < i);
            //}

            //1
            //4
            //4


            // loop
            // For Loop
            // While
            // Do While


            //for (int i = 0; i < 20; i++) // i = i + 2
            //{
            //    if(i / 2 == 1 && i < 20)
            //    Console.WriteLine(i);               
            //}


            //for (int i = 0; i < 20; i++) // i = i + 2
            //{
            //   // if ((i / 2) * 2 == i)
            //     //   Console.WriteLine(i);

            //    if((i& 1) == 0)
            //       Console.WriteLine(i);
            // }


            //for (int i = 0; i < 20; i++) // i = i + 2
            //{
            //    double x = i / 2.0;

            //    if (Convert.ToInt16(x) == x)
            //        Console.WriteLine(i);

            //}

            //int x = 5;
            //while (x < 6)
            //{
            //    Console.WriteLine(x);
            //    x++;
            //}

            //do 
            //{
            //    Console.WriteLine(x);
            //    x++;
            //} while (x < 5);


            //for (int i = 0; i < 10; i++)
            //{
            //    for (int j = 0; j < i; i++)
            //    {
            //        Console.WriteLine("*");
            //    }
            //}

            //*
            //***
            //*****
            //*******
            //*********
            //*******
            //*****
            //***
            //*
           



            Console.ReadLine();
        }

        //public void Test1()
        //{
        //    Console.WriteLine("Ahmad Saleh");




        //    DateTime dt = DateTime.Now.AddDays(-100);
        //    int dt1 = DateTime.Now.Year;
        //    int dt2 = DateTime.Now.Month;
        //    int dt3 = DateTime.Now.Day;
        //    string dt4 = DateTime.Now.DayOfWeek.ToString();
        //    int dt5 = DateTime.Now.DayOfYear;






        //    Console.WriteLine("This is Ahmad Saleh"); // This is Ahmad Saleh
        //    Console.WriteLine("This is" + 10 + 20 + "Ahmad Saleh"); // This is 1020 Ahmad Saleh, this is 30 Ahmad Saleh
        //    Console.WriteLine(10 + 20 + " This is Ahmad Saleh"); // 30 This is Ahmad Saleh. 1020 this is ahmad saleh
        //    Console.WriteLine("This is" + (10 + 20) + "Ahmad Saleh"); // This is 30 Ahmad Saleh
        //                                                              // "This is" + 30 + "Ahmad Saleh"
        //    Console.WriteLine((10 * 3) + 150 / (10 + 20)); // 170 / 30 ,,, 6 ,,, 80
        //                                                   // 30 + 150 / 30
        //                                                   //30 + 5 = 35

        //    Console.WriteLine(((10 * 3) + 150) - 25 * 3 + "Ahmad" + 30 / (10 + 20));// 105Ahmad1, 
        //                                                                            //((30) + 150)  - 25 * 3 + "Ahmad" + 30 / 30
        //                                                                            //  180 - 25 * 3 + "Ahmad" + 1
        //                                                                            //   180 - 75 + "Ahmad" + 1
        //                                                                            //        105Ahmad1

        //    Console.WriteLine(((10 * 3) + 150) - 25 * 3 + "Ahmad" + 30 + (10 + 20));// 105Ahmad1, 

        //    // (), *,/,+,- (left to right)


        //    //Console.WriteLine(dt);
        //    //Console.WriteLine(dt.ToString("dd-mm-yyyy"));
        //    //Console.WriteLine(dt.ToString("dd-MMM-YYYY"));
        //    //Console.WriteLine(dt.ToString("d"));
        //    //Console.WriteLine(dt1);
        //    //Console.WriteLine(dt2);
        //    //Console.WriteLine(dt3);
        //    //Console.WriteLine(dt5);
        //    //Console.WriteLine(DateTime.Now.DayOfWeek);







        //    Int16 num2 = 32767;
        //    short num22 = 50;
        //    short num223 = 5000;

        //    int num1 = 2147483647;
        //    Int32 num4 = 10;

        //    Int64 num3 = 10;
        //    long num33 = 50;

        //    Int32 ww = num4 + num4;

        //    Int32 xxxx = num223 + num223;


        //    double f1 = 10.052;
        //    float f2 = 999.052f;
        //    decimal f3 = 10.052m;

        //    bool b1 = true;
        //    char c1 = 'a';
        //    // char c2 = char("5");

        //    int x = 65;
        //    char y = (char)x;

        //    char xx = 'A';
        //    int xxx = (int)xx;


        //    //Console.WriteLine(y);
        //    // Console.WriteLine(xxx);
        //    //Console.WriteLine(c2);

        //    string s1 = "Ahmad";
        //    string s2 = "10.5";
        //    string s3 = "t";


        //    // Console.WriteLine(f1 + f2);
        //    // Console.WriteLine(Convert.ToDecimal(f1) + f3);
        //    // Console.WriteLine(Convert.ToDecimal(f2) + f3);

        //    // Console.WriteLine(f1 + Convert.ToDouble(f3));



        //    //Console.WriteLine(f1);
        //    //Console.WriteLine(f2);
        //    //Console.WriteLine(f3);
        //    //Console.WriteLine("----float ----");
        //    //Console.WriteLine(float.MinValue);
        //    //Console.WriteLine(float.MaxValue);
        //    //Console.WriteLine("----double ----");
        //    //Console.WriteLine(double.MinValue);
        //    //Console.WriteLine(double.MaxValue);
        //    //Console.WriteLine("----decimal ----");
        //    //Console.WriteLine(decimal.MinValue);
        //    //Console.WriteLine(decimal.MaxValue);
        //    //Console.WriteLine(num4);
        //    //Console.WriteLine(num3);
        //    //Console.WriteLine(num33);


        //    // int 16: 2 Byte --> 16 bits (-32768 -> 32767)
        //    // int 32: 4 byte --> 32 bits (-2,147,483,647 -> 2,147,483,647)
        //    // int 64: 8 byte --> 64 bits

        //    // double : 8 byte --> 64 bit (fast)
        //    // float : 4 byte --> 32 bits ( fastest) 
        //    // decimal : 16 byte --> 128 bits  (slowest)
        //}

        //public void IfStatement()
        //{
        //    // if 
        //    // if else
        //    // if else if

        //    if (10 > 50)
        //        Console.WriteLine("true");
        //    else
        //        Console.WriteLine("false");


        //    if (100 > 30 && 20 > 10)
        //        Console.WriteLine("5 > 3");
        //    else if (5 > 7)
        //        Console.WriteLine("8 > 7");
        //    else if (10 > 7)
        //        Console.WriteLine("10 > 7");
        //    else
        //        Console.WriteLine("Ahmad");




        //    if (10 > 30)
        //        Console.WriteLine("5 > 3");
        //    if (5 > 7)
        //        Console.WriteLine("8 > 7");
        //    if (10 > 7)
        //        Console.WriteLine("10 > 7");

        //    int x = 92;
        //    if (x >= 90 && x < 100)
        //        Console.WriteLine("Excellent");
        //    else if (x >= 80 && x < 90)
        //        Console.WriteLine("Very Good");
        //    else if (x >= 70 && x < 80)
        //        Console.WriteLine("Good");
        //    else if (x >= 60 && x < 70)
        //        Console.WriteLine("Bad");
        //    else if (x >= 50 && x < 60)
        //        Console.WriteLine("Fail");


        //    switch (x)
        //    {
        //        case 90:
        //        case 92:
        //            Console.WriteLine("Excellent");
        //            break;
        //        case 80:
        //            Console.WriteLine("Very Good");
        //            break;
        //        case 70:
        //            Console.WriteLine("Good");
        //            break;
        //        default:
        //            Console.WriteLine("Bad");
        //            break;
        //    }
        //}
    }


}
