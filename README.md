# ПР28. Тестирование чёрным ящиком

Исходник: Program.cs. Сборка установленным C#-компилятором: `csc /optimize+ /out:program.exe Program.cs`, затем `program.exe`. Совместимо с C# 5 и .NET Framework 4+.

Классы CalcDelivery: недопустимый вес и три весовых интервала × две срочности = 7. Grade: недопустимые ниже 0 и выше 100, интервалы 0–49,50–69,70–84,85–100 = 6. CheckPassword: короткий; без цифры; с цифрой без заглавной; допустимый = 4.

Границы доставки 0,5,20, шкалы 0,50,70,85,100 проверены соседями. Дополнительные пароли проверяют первую, среднюю, последнюю заглавную, длины 7/8 и null. Таблица EstimateDays содержит 16 заранее рассчитанных по контракту ожиданий: 8 расстояний × 2 срочности. Поведение исходной реализации не используется как эталон. Пакет сохраняет проверки белого ящика; размер каждого фактического прогона указан ниже.

## Фактический прогон

| Проверка | По спецификации | Исходный код | Исправленный | Исходный вердикт |
|---|---|---|---|---|
| CalcDelivery(-3,false) | -1 | -1 | -1 | OK |
| CalcDelivery(-3,true) | -1 | -1 | -1 | OK |
| CalcDelivery(0,false) | -1 | -1 | -1 | OK |
| CalcDelivery(0,true) | -1 | -1 | -1 | OK |
| CalcDelivery(1,false) | 250 | 250 | 250 | OK |
| CalcDelivery(1,true) | 500 | 500 | 500 | OK |
| CalcDelivery(3,false) | 250 | 250 | 250 | OK |
| CalcDelivery(3,true) | 500 | 500 | 500 | OK |
| CalcDelivery(5,false) | 250 | 250 | 250 | OK |
| CalcDelivery(5,true) | 500 | 500 | 500 | OK |
| CalcDelivery(6,false) | 350 | 350 | 350 | OK |
| CalcDelivery(6,true) | 700 | 700 | 700 | OK |
| CalcDelivery(7,false) | 350 | 350 | 350 | OK |
| CalcDelivery(7,true) | 700 | 700 | 700 | OK |
| CalcDelivery(19,false) | 350 | 350 | 350 | OK |
| CalcDelivery(19,true) | 700 | 700 | 700 | OK |
| CalcDelivery(20,false) | 350 | 350 | 350 | OK |
| CalcDelivery(20,true) | 700 | 700 | 700 | OK |
| CalcDelivery(21,false) | 570 | 570 | 570 | OK |
| CalcDelivery(21,true) | 1140 | 1140 | 1140 | OK |
| CalcDelivery(25,false) | 570 | 570 | 570 | OK |
| CalcDelivery(25,true) | 1140 | 1140 | 1140 | OK |
| CheckPassword(None) | Короткий пароль | EXCEPTION:NullReferenceException | Короткий пароль | ДЕФЕКТ |
| CheckPassword() | Короткий пароль | Короткий пароль | Короткий пароль | OK |
| CheckPassword(a1b2c3d) | Короткий пароль | Короткий пароль | Короткий пароль | OK |
| CheckPassword(abcdefgh) | Нет цифры | Нет цифры | Нет цифры | OK |
| CheckPassword(a1b2c3d4) | Нет заглавной буквы | Нет заглавной буквы | Нет заглавной буквы | OK |
| CheckPassword(A1b2c3d4) | OK | OK | OK | OK |
| CheckPassword(a1b2cD3f) | OK | Нет заглавной буквы | OK | ДЕФЕКТ |
| CheckPassword(a1b2c3dA) | OK | Нет заглавной буквы | OK | ДЕФЕКТ |
| CheckPassword(Abcdefgh) | Нет цифры | Нет цифры | Нет цифры | OK |
| Grade(-1) | Ошибка | Ошибка | Ошибка | OK |
| Grade(0) | 2 | 2 | 2 | OK |
| Grade(1) | 2 | 2 | 2 | OK |
| Grade(30) | 2 | 2 | 2 | OK |
| Grade(49) | 2 | 2 | 2 | OK |
| Grade(50) | 3 | 3 | 3 | OK |
| Grade(51) | 3 | 3 | 3 | OK |
| Grade(60) | 3 | 3 | 3 | OK |
| Grade(69) | 3 | 3 | 3 | OK |
| Grade(70) | 4 | 4 | 4 | OK |
| Grade(71) | 4 | 4 | 4 | OK |
| Grade(75) | 4 | 4 | 4 | OK |
| Grade(84) | 4 | 4 | 4 | OK |
| Grade(85) | 5 | 4 | 5 | ДЕФЕКТ |
| Grade(86) | 5 | 5 | 5 | OK |
| Grade(90) | 5 | 5 | 5 | OK |
| Grade(99) | 5 | 5 | 5 | OK |
| Grade(100) | 5 | 5 | 5 | OK |
| Grade(101) | Ошибка | Ошибка | Ошибка | OK |
| EstimateDays(-1,false) | -1 | 1 | -1 | ДЕФЕКТ |
| EstimateDays(-1,true) | -1 | 0 | -1 | ДЕФЕКТ |
| EstimateDays(0,false) | 1 | 1 | 1 | OK |
| EstimateDays(0,true) | 1 | 0 | 1 | ДЕФЕКТ |
| EstimateDays(100,false) | 1 | 2 | 1 | ДЕФЕКТ |
| EstimateDays(100,true) | 1 | 1 | 1 | OK |
| EstimateDays(101,false) | 2 | 2 | 2 | OK |
| EstimateDays(101,true) | 1 | 1 | 1 | OK |
| EstimateDays(500,false) | 2 | 2 | 2 | OK |
| EstimateDays(500,true) | 1 | 1 | 1 | OK |
| EstimateDays(501,false) | 4 | 4 | 4 | OK |
| EstimateDays(501,true) | 2 | 2 | 2 | OK |
| EstimateDays(2000,false) | 4 | 7 | 4 | ДЕФЕКТ |
| EstimateDays(2000,true) | 2 | 3 | 2 | ДЕФЕКТ |
| EstimateDays(2001,false) | 7 | 7 | 7 | OK |
| EstimateDays(2001,true) | 4 | 3 | 4 | ДЕФЕКТ |

EstimateDays: четыре независимые причины дефектов — нет проверки отрицательного расстояния; <100 вместо <=100; <2000 вместо <=2000; округление срочного срока вниз вместо вверх. Границы 100/101, 2000/2001 и отрицательный вход остаются регрессионными кейсами.

Исправленная версия: 66/66; провалов 0.
