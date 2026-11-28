using System;
using System.Collections.Generic;

class Program {
	class CPU {
		public Stack<int> stack; // стек с числами
		public int pc, zf, cf = 0; // флаги
		public List<int> cmds; // массив команд

		// конструктор класса
		public CPU() {
			stack = new Stack<int>();
			cmds = new List<int>();
			
			pc = 0;
			zf = 0;
			cf = 0;
		}

		public void PrintStatus() {
			Console.WriteLine("CPU_STATUS: PC = " + Convert.ToString(pc) + ", CF = "
				+ Convert.ToString(cf) + ", ZF = " + Convert.ToString(zf) + ";");

			string str = "";
			foreach(int value in stack) str = Convert.ToString(value) + ", " + str;
			Console.WriteLine("STACK (" + str + ')');
			Console.WriteLine("");
		}

		public string IntToBin(int value, int length) {
			string result = Convert.ToString(value, 2);
			while (result.Length < length)
				result = "0" + result;

			return result;
		}

		public void Add() {
			int oper2 = stack.Pop();
			int oper1 = stack.Pop();
			int result = oper1 + oper2;
			if (result > 15) {
				cf = 1;
			} else {
				cf = 0;
			}

			// результат сложения кладется на стек
			stack.Push(result);
		}

		public void Cmp() {
			int oper2 = stack.Pop();
			int oper1 = stack.Pop();
			if (oper2 > oper1) {
				zf = 1;
			} else {
				zf = 0;
			}

			// возвращаем числа на стек в том же порядке
			stack.Push(oper1);
			stack.Push(oper2);
		}

		public void AddCmd(string cmd) {
			cmd = cmd.Trim();
			string[] words = cmd.Split(' ');
			if (words[0] == "push") {
				int value;
				if (Int32.TryParse(words[1], out value)) {
					cmds.Add(0x10000);
					cmds.Add(value);
				} else {
					Console.WriteLine("Ошибка: введено некоретное число при вызове метода PUSH.");
				}

			} else if (words[0] == "add") {
				cmds.Add(0x20000);

			} else if (words[0] == "cmp") {
				cmds.Add(0x30000);

			} else if (words[0] == "exit") {
				cmds.Add(0x00000);

			} else {
				Console.WriteLine("Ошибка: введенная комана не может быть распознанна.");
			}

		}

		public bool RunOneCmd() {
			bool result = true;
			int cmd = cmds[pc]; // получение текущей команды
			int cmdType = (cmd >> 16) & 15; // опредление типа команды

			switch (cmdType) {
				case 0 :
					result = false;
					break;
				
				case 1 :
					pc = pc + 1;
					int value = cmds[pc];
					stack.Push(value);
					break;

				case 2 :
					Add();
					break;

				case 3 : 
					Cmp();
					break;
			}

			pc = pc + 1;
			return result;
		}
	}

	static void Main() {
		CPU my_cpu = new CPU();
		Console.WriteLine("Введите команды:");

		string cmd = "";
		while (cmd != "run") {
			cmd = Console.ReadLine();
			if (cmd != "run")
				my_cpu.AddCmd(cmd);
		}

		Console.WriteLine("");
		while (my_cpu.RunOneCmd())
			my_cpu.PrintStatus();

		for (int i = 0; i < my_cpu.cmds.Count - 1; i++)
			Console.WriteLine(my_cpu.cmds[i]);
	}
}