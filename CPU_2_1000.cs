using System;
using System.Collections.Generic;

class Program {
	class CPU {
		public Stack<int> stack;
		public int pc, cf = 0; // флаги
		public Dictionary<string, int> regs; // регистры 4-битовые
		public int[] cmds; // массив команд
		public int[] mem = {6, // длина массива памяти 
							3, 2, 1, // первый вектор
							8, 9, 4}; // второй вектор

		public string IntToBin(int value, int length) {
			string result = Convert.ToString(value, 2);
			while (result.Length < length)
				result = "0" + result;

			return result;
		}

		public void PrintStatus() {
			Console.WriteLine("CPU_STATUS: PC = " + Convert.ToString(pc) + ", CF = "
				+ Convert.ToString(cf) + ";");
			string str = "EAX = " + Convert.ToString(regs["eax"]) + ", "
				+ "EBX = " + Convert.ToString(regs["ebx"]) +  ", "
				+ "ECX = " + Convert.ToString(regs["ecx"]) +  ", "
				+ "EDX = " + Convert.ToString(regs["edx"]) +  ";";
			Console.WriteLine(str);
			str = "";
			foreach(int value in stack) str = Convert.ToString(value) + ", " + str;
			Console.WriteLine("STACK (" + str + ')');
			Console.WriteLine("");
		}

		public CPU() {
			regs = new Dictionary<string, int>();
			regs.Add("eax", 0);
			regs.Add("ebx", 0);
			regs.Add("ecx", 0);
			regs.Add("edx", 0);

			stack = new Stack<int>();
			// заполнение команд
			cmds = new int[19];
			int k = 0;
			for (int i = 0; i < 3; i++) {
				cmds[i + 0 + k] = 0x10000; // запушили текущие элементы векторов
				cmds[i + 1 + k] = 0x20000; // перемножили текущие элементы
				cmds[i + 2 + k] = 0x90000; // сохранили результат на стеке
				cmds[i + 3 + k] = 0x30000; // сложили младшие биты со стека
				cmds[i + 4 + k] = 0x40000; // сложили старшие биты со стека
				cmds[i + 5 + k] = 0x90000; // сохранили результат на стеке

				k = k + 5;
			}
			cmds[18] = 0x0000; // выход из цикла
		}

		public void Add(ref int oper1, int oper2) {
			int result = oper1 + oper2;
			if (result > 15) {
				cf = 1;
				string bin_result = IntToBin(result, 8);
				oper1 = Convert.ToInt32(bin_result.Substring(4), 2);
			} else {
				cf = 0;
				oper1 = result;
			}
		}

		// сложение с переносом
		public void Adc(ref int oper1, int oper2) {
			int result = oper1 + oper2 + cf;
			if (result > 15) {
				cf = 1;
				oper1 = result;
				
			} else {
				cf = 0;
				oper1 = result;
			}
		}

		// умножение
		public void Mul(int oper) {
			int result = oper * regs["eax"];
			if (result > 15) {
				cf = 1;
				string bin_result = IntToBin(result, 8);
				regs["edx"] = Convert.ToInt32(bin_result.Substring(0, 4), 2);
				regs["eax"] = Convert.ToInt32(bin_result.Substring(4), 2);
				
			} else {
				cf = 0;
				regs["edx"] = 0;
				regs["eax"] = result;	
			}
		}

		public bool RunOneCmd() {
			bool result = true;
			int cmd = cmds[pc]; // получение текущей команды
			int cmdType = (cmd >> 16) & 15; // опредление типа команды

			int oper1, oper2, eax, edx;
			switch (cmdType) {
				case 0 : // выход из цикла
					result = false;
					break;
					
				case 1 : // пушим текущие элементы векторов на стек
					oper1 = mem[(pc / 5) + 1];
					oper2 = mem[(pc / 5) + 1 + (mem[0] / 2)];
					stack.Push(oper1);
					stack.Push(oper2);
					break;

				case 2 : // поднимаем элементы со стека, перемножаем
					oper2 = stack.Pop();
					oper1 = stack.Pop();
					regs["eax"] = oper1;
					Mul(oper2);
					break;

				case 3 : // берем два элемента со стека, распределяем по регистрам биты, складываем младшие
					oper2 = stack.Pop();
					oper1 = stack.Pop();

					string binOper1, binOper2;
					binOper1 = IntToBin(oper1, 8);
					binOper2 = IntToBin(oper2, 8);
					regs["edx"] = Convert.ToInt32(binOper1.Substring(0, 4), 2);
					regs["eax"] = Convert.ToInt32(binOper1.Substring(4), 2);
					regs["ecx"] = Convert.ToInt32(binOper2.Substring(0, 4), 2);
					regs["ebx"] = Convert.ToInt32(binOper2.Substring(4), 2);
					PrintStatus();

					eax = regs["eax"];
					Add(ref eax, regs["ebx"]);	
					regs["eax"] = eax;			
					break;

				case 4 : // с переносом складываем старшие биты
					edx = regs["edx"];
					Adc(ref edx, regs["ecx"]);
					regs["edx"] = edx;
					break;

				case 9 : // сохраняем текущий результат умножения или сложения на стек
					string bin_result = IntToBin(regs["edx"], 4) + IntToBin(regs["eax"], 4);
					stack.Push(Convert.ToInt32(bin_result, 2));
					break;
			}

			pc = pc + 1;
			return result;
		}
	}

	static void Main() {
		CPU my_cpu = new CPU();
		my_cpu.stack.Push(0); // изначально результат свертки = 0
		while (my_cpu.RunOneCmd())
			my_cpu.PrintStatus();

	}

}