using System;
using System.Collections.Generic;

class Program {
	class CPU {
		public Stack<string> stack;
		public int pc, cf = 0; // счетчик команд (индекс текущей команды), флаг cf	
		public Dictionary<string, int> regs; // регистры 4-битовые
		public int[] cmds; // массив команд
		public int[] mem = {6, // длина массива памяти 
							3, 2, 1, // первый вектор
							8, 9, 4}; // второй вектор
		
		// функция для конвертирования числа в битовую строку
		public string IntToBin(int value, int length) {
			string result = Convert.ToString(value, 2);
			while (result.Length < length)
				result = "0" + result;

			return result;
		}

		public void PrintStack() {
			string str = "";
			foreach(string value in stack) str = value + ", " + str;
			Console.WriteLine("STACK: " + str);
		}

		public void PrintStatus() {
			Console.WriteLine("CPU_STATUS: PC = " + Convert.ToString(pc) + ", CF = "
				+ Convert.ToString(cf) + ";");
			string str = "ECX = " + Convert.ToString(regs["ecx"]);
			Console.WriteLine(str);
			PrintStack();
			Console.WriteLine("");
		}

		// вращение трех верхних элементов стека вправо
		public void Ror() {
			string first = stack.Pop();
			string second = stack.Pop();
			string third = stack.Pop();

			stack.Push(first);
			stack.Push(third);
			stack.Push(second);
		}

		// вращение трех верхних элементов стека влево
		public void Rol() {
			string first = stack.Pop();
			string second = stack.Pop();
			string third = stack.Pop();

			stack.Push(second);
			stack.Push(first);
			stack.Push(third);
		}

		// вращение двух верхних элементов стека
		public void Swap() {
			string first = stack.Pop();
			string second = stack.Pop();	
			
			stack.Push(first);
			stack.Push(second);
		}

		// сложение
		public void Add() {
			int oper2 = Convert.ToInt32(stack.Pop(), 2);
			int oper1 = Convert.ToInt32(stack.Pop(), 2);

			int result = oper1 + oper2;
			if (result > 15) {
				cf = 1;
				stack.Push(IntToBin(result, 8).Substring(4, 4));

			} else {
				cf = 0;
				stack.Push(IntToBin(result, 4));
			}
		}

		// сложение с переносом
		public void Adc() {
			int oper2 = Convert.ToInt32(stack.Pop(), 2);
			int oper1 = Convert.ToInt32(stack.Pop(), 2);

			int result = oper1 + oper2 + cf;
			if (result > 15) {
				cf = 1;
				stack.Push(IntToBin(result, 8).Substring(4, 4));

			} else {
				cf = 0;
				stack.Push(IntToBin(result, 4));
			}
		}

		// умножение
		public void Mul() {
			int oper2 = Convert.ToInt32(stack.Pop(), 2);
			int oper1 = Convert.ToInt32(stack.Pop(), 2);
			
			int result = oper1 * oper2;
			if (result > 15) {
				cf = 1;
				string bin_result = IntToBin(result, 8);
				stack.Push(bin_result.Substring(0, 4));
				stack.Push(bin_result.Substring(4));
				
			} else {
				cf = 0;
				stack.Push("0000");
				stack.Push(IntToBin(result, 4));	
			}
		}

		public CPU() {
			regs = new Dictionary<string, int>();
			regs.Add("ecx", 0);

			stack = new Stack<string>();

			// заполнение массива команд
			cmds = new int[6 + ((mem[0] / 2) * 8) + 1];
			cmds[0] = 0x10000; // 1. ldc
			cmds[1] = mem[0] / 2; // значение регистра-счетчика (ECX)
			cmds[2] = 0x20000; // 2. push
			cmds[3] = 0;
			cmds[4] = 0x20000; // 2. push
			cmds[5] = 0;

			for (int i = 6; i < cmds.Length - 7; i = i + 8) {
				cmds[i + 0] = 0x30000; // 3. запушили текущие элементы векторов
				cmds[i + 1] = 0x40000; // 4. перемножили верхние значения на стеке
				cmds[i + 2] = 0x50000; // 5. сделали Rol
				cmds[i + 3] = 0x60000; // 6. сложили младшие биты со стека (Add)
				cmds[i + 4] = 0x70000; // 7. сделали Ror
				cmds[i + 5] = 0x80000; // 8. сложили старшие биты со стека (Adc)
				cmds[i + 6] = 0x90000; // 9. поменяли местами старшие и младшие биты (Swap)
				cmds[i + 7] = 0xA0000; // 10. декремент регистра-счетчика
			}
			cmds[ cmds.Length - 1 ] = 0x0000; // выход из цикла
		}

		public bool RunOneCmd() {
			bool result = true;
			int cmd = cmds[pc]; // получение текущей команды
			int cmdType = (cmd >> 16) & 15; // опредление типа команды
			
			int value, vec1, vec2;
			switch (cmdType) {
				case 0 : // выход из цикла работы процессора
					result = false;
					break;

				case 1 : // выполняем ldc (загружаем значение в регист-счетчик)
					pc = pc + 1;
					value = cmds[pc];
					regs["ecx"] = value;

					Console.WriteLine("1. LDC");
					break;

				case 2 : // делаем push, счетчик команд увеличивается на два
					pc = pc + 1;
					value = cmds[pc];
					stack.Push(IntToBin(value, 4));

					Console.WriteLine("2. PUSH VALUE");
					break;

				case 3 : // пушим текущие элементы векторов на стек
					vec1 = mem[regs["ecx"]];
					vec2 = mem[regs["ecx"] + (mem[0] / 2)];

					stack.Push(IntToBin(vec1, 4));
					stack.Push(IntToBin(vec2, 4));

					Console.WriteLine("3. PUSH V1, PUSH V2");
					break;

				case 4 : // перемножаем верхние элементы на стеке
					Mul();
					Console.WriteLine("4. MUL");
					break;

				case 5 : // вращаем три верхних элемента влево
					Rol();
					Console.WriteLine("5. ROL");
					break;

				case 6 : // складывааем верхние элементы (это младшие биты)
					Add();
					Console.WriteLine("6. ADD");
					break;

				case 7 : // вращаем три верхних элемента вправо
					Ror();
					Console.WriteLine("7. ROR");
					break;

				case 8 : // складываем с переносом верхние элементы (это старшие биты)
					Adc();
					Console.WriteLine("8. ADC");
					break;

				case 9 : // меянем местами два верхних элемента
					Swap();
					Console.WriteLine("9. SWAP");
					break;

				case 10 : // декрементируем регистр-счетчик
					regs["ecx"] = regs["ecx"] - 1;
					Console.WriteLine("10. DEC ECX");
					break;		

			}

			pc = pc + 1;
			return result;
		}

	}

	static void Main() {	
		Console.WriteLine("");

		CPU my_cpu = new CPU();
		while (my_cpu.RunOneCmd())
			my_cpu.PrintStatus();

		string mlb, stb;
		mlb = my_cpu.stack.Pop();
		stb = my_cpu.stack.Pop();

		Console.WriteLine("");
		Console.WriteLine("РЕЗУЛЬТАТ СВЕРТКИ = " + Convert.ToInt32(stb + mlb, 2));
	}
}