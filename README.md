# BaiTap_LTNC
Bài 1:
Bài tập: Xây dựng chương trình xử lý ma trận
Yêu cầu chức năng:
Nhập và hiển thị ma trận
Người dùng nhập kích thước (số dòng, số cột).
Nhập giá trị cho từng phần tử của ma trận.
Hiển thị ma trận dưới dạng bảng.
Cộng hai ma trận
Cho phép nhập hai ma trận A và B có cùng kích thước.
Thực hiện phép cộng và in ra kết quả A + B.
Nhân hai ma trận
Cho phép nhập hai ma trận A và B.
Nếu số cột của A bằng số dòng của B thì thực hiện phép nhân và in kết quả A × B.
Nếu không thì thông báo không thể nhân.
Chuyển vị ma trận
Cho phép tính và in ra ma trận chuyển vị của A (Aᵀ).
Tìm giá trị lớn nhất và nhỏ nhất
Xác định và in ra phần tử lớn nhất, nhỏ nhất trong ma trận.
(Tuỳ chọn nâng cao)
Tính định thức của ma trận vuông.
Kiểm tra xem ma trận có phải là ma trận đối xứng hay không.
 
Bài 2
Bài tập: Cài đặt thuật toán Tìm kiếm và Sắp xếp
Yêu cầu:
Xây dựng lớp ArrayProcessor
Thuộc tính: một mảng số nguyên (int[]).
Các phương thức:
Input() – cho phép nhập mảng từ bàn phím.
Display() – hiển thị mảng.
BubbleSort() – cài đặt thuật toán sắp xếp nổi bọt để sắp xếp mảng tăng dần.
QuickSort(int left, int right) – cài đặt thuật toán sắp xếp nhanh.
LinearSearch(int key) – cài đặt thuật toán tìm kiếm tuyến tính, trả về vị trí đầu tiên tìm thấy.
BinarySearch(int key) – cài đặt thuật toán tìm kiếm nhị phân (áp dụng sau khi đã sắp xếp).
Xây dựng chương trình chính (Program)
Cho nhập một mảng số nguyên.
In ra mảng ban đầu.
Sắp xếp mảng bằng Bubble Sort và in kết quả.
Sắp xếp mảng bằng Quick Sort và in kết quả.
Cho phép nhập một số cần tìm, tìm bằng Linear Search và Binary Search, in kết quả.
 
Bài 3
Yêu cầu:
Xây dựng chương trình TextProcessor để thực hiện các thao tác với một đoạn văn bản do người dùng nhập vào:
Chuẩn hóa văn bản:
Xóa khoảng trắng thừa (chỉ giữ 1 khoảng trắng giữa các từ).
Chuyển ký tự đầu mỗi câu thành chữ hoa.
Thống kê văn bản:
Đếm tổng số từ.
Đếm số lượng từ khác nhau (distinct words).
Thống kê tần suất xuất hiện của mỗi từ (không phân biệt hoa/thường).
Hiển thị kết quả:
In ra văn bản đã chuẩn hóa.
In bảng thống kê tần suất từ.
Bài 4:
Title:  
Change base number system (16, 10, 2) program.
Background Context
A numeral system (or system of numeration) is a writing system for expressing numbers, that is, a mathematical notation for representing numbers of a given set, using digits or other symbols in a consistent manner. It can be seen as the context that allows the symbols "11" to be interpreted as the binary symbol for three, the decimal symbol for eleven, or a symbol for other numbers in different bases.
The binary number system is a numbering system that represents numeric values using two unique digits (0 and 1). Most computing devices use binary numbering to represent electronic circuit voltage state, (i.e., on/off switch), which considers 0 voltage input as off and 1 input as on.
The hexadecimal numbering system uses combinations of 16 character digits to represent all numerical values. Hexadecimal uses all ten numbers in the decimal system (0, 1, 2, 3, 4, 5, 6, 7, 8, and 9) and letters A through F. Anyone who has designed a web page has encountered hexadecimal value when doing colors. For example, to create red text use the HTML color code #FF0000, which translates to 255 Red, 0 Green, and 0 Blue in hexadecimal.
Although binary calculations performed some simple but very long. Decimal system is incompatible with the computer. People often use the system 16 (hexadecimal) for performing short number that converts the binary system very simple.
 
Program Specifications
Design a program that allows users choose the input base system (2, 10, 16) and the output base system (2,10,16)  then enter input value, the program will print the equivalent output value
The program should be repetitive until users close the program
Function details:
1.   	Required user choose the base number input ( example 1 is binary, 2 is decimal,  3 is hexadecimal)
2.   	Required user choose the base number out ( example 1 is binary, 2 is decimal,  3 is hexadecimal)
3.   	Required user enter the input value;
4.   	Program process and print output value;
Expectation of User interface:
 
 
Guidelines
1. Example: convert 535 (DEC) to HEC
2. Example : convert 217 (HEX) to DEC
3. Example convert 27 (DEC) to BIN
 
4. Example convert 11011 (BIN) to DEC


Bài 5:
Viết một chương trình C# chạy trên console để quản lý thông tin sinh viên.
 Mỗi sinh viên có các thuộc tính:
Name (họ tên sinh viên, kiểu chuỗi)
Semester (học kỳ, kiểu số nguyên)
CourseName (tên môn học, chỉ cho phép: Java, .Net, C/C++)
Các chức năng yêu cầu
1. Đọc danh sách sinh viên từ tệp
2. Cho phép tìm kiếm sinh viên theo name
3. Cho phép sửa hoặc xóa thông tin của sinh viên
4. Cho phép thống kê số lần đăng ký 
Thống kê số lần đăng ký khóa học của từng sinh viên.
Kết quả hiển thị:
Student Name | Course | Total of Course
Ví dụ:
Nguyen Van A | Java | 2
Nguyen Van B | Java | 1
Nguyen Van C | Java | 1
 
 

