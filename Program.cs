using System;using System.Collections.Generic;using System.Diagnostics;using System.Globalization;
class Program {
 static HashSet<string> coverage=new HashSet<string>();static int total,failed;
 static bool T(string key,bool c){coverage.Add(key+(c?".true":".false"));return c;}
 static int OriginalDelivery(int w,bool x,int tariff){int p=tariff;if(T("Delivery.heavy",w>5))p+=100;if(T("Delivery.veryheavy",w>20))p+=250;if(T("Delivery.express",x))p*=2;return p;}
 static string OriginalPassword(string s){if(T("Password.short",s.Length<8))return "Короткий пароль";bool digit=false;for(int i=0;T("Password.loop",i<s.Length);i++)if(T("Password.digit",char.IsDigit(s[i])))digit=true;if(T("Password.noDigit",!digit))return "Нет цифры";if(T("Password.firstUpper",char.IsUpper(s[0])))return "OK";return "Нет заглавной буквы";}
 static string OriginalGrade(int s){if(T("Grade.invalid",s<0||s>100))return "Ошибка";if(T("Grade.five",s>85))return "5";if(T("Grade.four",s>=70))return "4";if(T("Grade.three",s>=50))return "3";return "2";}
 // Исправления: валидация веса, null-безопасность, поиск заглавной в любой позиции, >=85.
 static int Delivery(int w,bool x,int tariff,bool discount){if(w<=0)return -1;int p=tariff;if(w>5)p+=100;if(w>20)p+=250;if(x)p*=2;if(discount&&w>20)p=p*95/100;return p;}
 static string Password(string s){if(s==null||s.Length<8)return "Короткий пароль";bool d=false,u=false;foreach(char c in s){d|=char.IsDigit(c);u|=char.IsUpper(c);}if(!d)return "Нет цифры";if(!u)return "Нет заглавной буквы";return "OK";}
 static string Grade(int s){if(s<0||s>100)return "Ошибка";if(s>=85)return "5";if(s>=70)return "4";if(s>=50)return "3";return "2";}
 static int OriginalDays(int d,bool e){int n;if(d<100)n=1;else if(d<=500)n=2;else if(d<2000)n=4;else n=7;if(e)n/=2;return n;}
 static int Days(int d,bool e){if(d<0)return -1;int n=d<=100?1:d<=500?2:d<=2000?4:7;return e?(n+1)/2:n;}
 static string Get(Func<string> f){try{return f();}catch(Exception e){return "EXCEPTION:"+e.GetType().Name;}}
 static void Check(string name,Func<string> original,Func<string> fixedCode,string expected){string old=Get(original),now=Get(fixedCode);total++;if(now!=expected)failed++;Console.WriteLine("| {0} | {1} | {2} | {3} | {4} |",name,expected,old,now,old==expected?"OK":"ДЕФЕКТ");}
 static void Header(){Console.WriteLine("| Проверка | По спецификации | Исходный код | Исправленный | Исходный вердикт |\n|---|---|---|---|---|");}
 static void End(){Console.WriteLine("\nИсправленная версия: {0}/{1}; провалов {2}.",total-failed,total,failed);if(failed!=0)Environment.Exit(1);}
 static void Main(){Console.OutputEncoding=new System.Text.UTF8Encoding(false);CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;Header();
Check("CalcDelivery(-3,false)",()=>(Delivery(-3,false,250,true)).ToString(),()=>(Delivery(-3,false,250,true)).ToString(),"-1");
Check("CalcDelivery(-3,true)",()=>(Delivery(-3,true,250,true)).ToString(),()=>(Delivery(-3,true,250,true)).ToString(),"-1");
Check("CalcDelivery(0,false)",()=>(Delivery(0,false,250,true)).ToString(),()=>(Delivery(0,false,250,true)).ToString(),"-1");
Check("CalcDelivery(0,true)",()=>(Delivery(0,true,250,true)).ToString(),()=>(Delivery(0,true,250,true)).ToString(),"-1");
Check("CalcDelivery(1,false)",()=>(Delivery(1,false,250,true)).ToString(),()=>(Delivery(1,false,250,true)).ToString(),"250");
Check("CalcDelivery(1,true)",()=>(Delivery(1,true,250,true)).ToString(),()=>(Delivery(1,true,250,true)).ToString(),"500");
Check("CalcDelivery(3,false)",()=>(Delivery(3,false,250,true)).ToString(),()=>(Delivery(3,false,250,true)).ToString(),"250");
Check("CalcDelivery(3,true)",()=>(Delivery(3,true,250,true)).ToString(),()=>(Delivery(3,true,250,true)).ToString(),"500");
Check("CalcDelivery(5,false)",()=>(Delivery(5,false,250,true)).ToString(),()=>(Delivery(5,false,250,true)).ToString(),"250");
Check("CalcDelivery(5,true)",()=>(Delivery(5,true,250,true)).ToString(),()=>(Delivery(5,true,250,true)).ToString(),"500");
Check("CalcDelivery(6,false)",()=>(Delivery(6,false,250,true)).ToString(),()=>(Delivery(6,false,250,true)).ToString(),"350");
Check("CalcDelivery(6,true)",()=>(Delivery(6,true,250,true)).ToString(),()=>(Delivery(6,true,250,true)).ToString(),"700");
Check("CalcDelivery(7,false)",()=>(Delivery(7,false,250,true)).ToString(),()=>(Delivery(7,false,250,true)).ToString(),"350");
Check("CalcDelivery(7,true)",()=>(Delivery(7,true,250,true)).ToString(),()=>(Delivery(7,true,250,true)).ToString(),"700");
Check("CalcDelivery(19,false)",()=>(Delivery(19,false,250,true)).ToString(),()=>(Delivery(19,false,250,true)).ToString(),"350");
Check("CalcDelivery(19,true)",()=>(Delivery(19,true,250,true)).ToString(),()=>(Delivery(19,true,250,true)).ToString(),"700");
Check("CalcDelivery(20,false)",()=>(Delivery(20,false,250,true)).ToString(),()=>(Delivery(20,false,250,true)).ToString(),"350");
Check("CalcDelivery(20,true)",()=>(Delivery(20,true,250,true)).ToString(),()=>(Delivery(20,true,250,true)).ToString(),"700");
Check("CalcDelivery(21,false)",()=>(Delivery(21,false,250,true)).ToString(),()=>(Delivery(21,false,250,true)).ToString(),"570");
Check("CalcDelivery(21,true)",()=>(Delivery(21,true,250,true)).ToString(),()=>(Delivery(21,true,250,true)).ToString(),"1140");
Check("CalcDelivery(25,false)",()=>(Delivery(25,false,250,true)).ToString(),()=>(Delivery(25,false,250,true)).ToString(),"570");
Check("CalcDelivery(25,true)",()=>(Delivery(25,true,250,true)).ToString(),()=>(Delivery(25,true,250,true)).ToString(),"1140");
Check("CheckPassword(None)",()=>(OriginalPassword(null)).ToString(),()=>(Password(null)).ToString(),"Короткий пароль");
Check("CheckPassword()",()=>(OriginalPassword("")).ToString(),()=>(Password("")).ToString(),"Короткий пароль");
Check("CheckPassword(a1b2c3d)",()=>(OriginalPassword("a1b2c3d")).ToString(),()=>(Password("a1b2c3d")).ToString(),"Короткий пароль");
Check("CheckPassword(abcdefgh)",()=>(OriginalPassword("abcdefgh")).ToString(),()=>(Password("abcdefgh")).ToString(),"Нет цифры");
Check("CheckPassword(a1b2c3d4)",()=>(OriginalPassword("a1b2c3d4")).ToString(),()=>(Password("a1b2c3d4")).ToString(),"Нет заглавной буквы");
Check("CheckPassword(A1b2c3d4)",()=>(OriginalPassword("A1b2c3d4")).ToString(),()=>(Password("A1b2c3d4")).ToString(),"OK");
Check("CheckPassword(a1b2cD3f)",()=>(OriginalPassword("a1b2cD3f")).ToString(),()=>(Password("a1b2cD3f")).ToString(),"OK");
Check("CheckPassword(a1b2c3dA)",()=>(OriginalPassword("a1b2c3dA")).ToString(),()=>(Password("a1b2c3dA")).ToString(),"OK");
Check("CheckPassword(Abcdefgh)",()=>(OriginalPassword("Abcdefgh")).ToString(),()=>(Password("Abcdefgh")).ToString(),"Нет цифры");
Check("Grade(-1)",()=>(OriginalGrade(-1)).ToString(),()=>(Grade(-1)).ToString(),"Ошибка");
Check("Grade(0)",()=>(OriginalGrade(0)).ToString(),()=>(Grade(0)).ToString(),"2");
Check("Grade(1)",()=>(OriginalGrade(1)).ToString(),()=>(Grade(1)).ToString(),"2");
Check("Grade(30)",()=>(OriginalGrade(30)).ToString(),()=>(Grade(30)).ToString(),"2");
Check("Grade(49)",()=>(OriginalGrade(49)).ToString(),()=>(Grade(49)).ToString(),"2");
Check("Grade(50)",()=>(OriginalGrade(50)).ToString(),()=>(Grade(50)).ToString(),"3");
Check("Grade(51)",()=>(OriginalGrade(51)).ToString(),()=>(Grade(51)).ToString(),"3");
Check("Grade(60)",()=>(OriginalGrade(60)).ToString(),()=>(Grade(60)).ToString(),"3");
Check("Grade(69)",()=>(OriginalGrade(69)).ToString(),()=>(Grade(69)).ToString(),"3");
Check("Grade(70)",()=>(OriginalGrade(70)).ToString(),()=>(Grade(70)).ToString(),"4");
Check("Grade(71)",()=>(OriginalGrade(71)).ToString(),()=>(Grade(71)).ToString(),"4");
Check("Grade(75)",()=>(OriginalGrade(75)).ToString(),()=>(Grade(75)).ToString(),"4");
Check("Grade(84)",()=>(OriginalGrade(84)).ToString(),()=>(Grade(84)).ToString(),"4");
Check("Grade(85)",()=>(OriginalGrade(85)).ToString(),()=>(Grade(85)).ToString(),"5");
Check("Grade(86)",()=>(OriginalGrade(86)).ToString(),()=>(Grade(86)).ToString(),"5");
Check("Grade(90)",()=>(OriginalGrade(90)).ToString(),()=>(Grade(90)).ToString(),"5");
Check("Grade(99)",()=>(OriginalGrade(99)).ToString(),()=>(Grade(99)).ToString(),"5");
Check("Grade(100)",()=>(OriginalGrade(100)).ToString(),()=>(Grade(100)).ToString(),"5");
Check("Grade(101)",()=>(OriginalGrade(101)).ToString(),()=>(Grade(101)).ToString(),"Ошибка");
Check("EstimateDays(-1,false)",()=>(OriginalDays(-1,false)).ToString(),()=>(Days(-1,false)).ToString(),"-1");
Check("EstimateDays(-1,true)",()=>(OriginalDays(-1,true)).ToString(),()=>(Days(-1,true)).ToString(),"-1");
Check("EstimateDays(0,false)",()=>(OriginalDays(0,false)).ToString(),()=>(Days(0,false)).ToString(),"1");
Check("EstimateDays(0,true)",()=>(OriginalDays(0,true)).ToString(),()=>(Days(0,true)).ToString(),"1");
Check("EstimateDays(100,false)",()=>(OriginalDays(100,false)).ToString(),()=>(Days(100,false)).ToString(),"1");
Check("EstimateDays(100,true)",()=>(OriginalDays(100,true)).ToString(),()=>(Days(100,true)).ToString(),"1");
Check("EstimateDays(101,false)",()=>(OriginalDays(101,false)).ToString(),()=>(Days(101,false)).ToString(),"2");
Check("EstimateDays(101,true)",()=>(OriginalDays(101,true)).ToString(),()=>(Days(101,true)).ToString(),"1");
Check("EstimateDays(500,false)",()=>(OriginalDays(500,false)).ToString(),()=>(Days(500,false)).ToString(),"2");
Check("EstimateDays(500,true)",()=>(OriginalDays(500,true)).ToString(),()=>(Days(500,true)).ToString(),"1");
Check("EstimateDays(501,false)",()=>(OriginalDays(501,false)).ToString(),()=>(Days(501,false)).ToString(),"4");
Check("EstimateDays(501,true)",()=>(OriginalDays(501,true)).ToString(),()=>(Days(501,true)).ToString(),"2");
Check("EstimateDays(2000,false)",()=>(OriginalDays(2000,false)).ToString(),()=>(Days(2000,false)).ToString(),"4");
Check("EstimateDays(2000,true)",()=>(OriginalDays(2000,true)).ToString(),()=>(Days(2000,true)).ToString(),"2");
Check("EstimateDays(2001,false)",()=>(OriginalDays(2001,false)).ToString(),()=>(Days(2001,false)).ToString(),"7");
Check("EstimateDays(2001,true)",()=>(OriginalDays(2001,true)).ToString(),()=>(Days(2001,true)).ToString(),"4");
Console.WriteLine("\nEstimateDays: четыре независимые причины дефектов — нет проверки отрицательного расстояния; <100 вместо <=100; <2000 вместо <=2000; округление срочного срока вниз вместо вверх. Границы 100/101, 2000/2001 и отрицательный вход остаются регрессионными кейсами.");End();}}