def to_bin(value, length : int):
    result = bin(value)[2:]

    while len(result) < length:
        result = '0' + result

    return result

class CPU():
	def reg_name(self, reg : int):
		if reg == 0: return 'eax'
		elif reg == 1: return 'ebx'
		elif reg == 2: return 'ecx'
		elif reg == 3: return 'edx'

	def status_info(self):
		print('CPU STATUS:')
		print(self.regs)
		print('CF = ' + str(self.cf))
		# print(self.memory)
		print('')

	def mov(self, oper2 : str):
		self.regs['eax'] = oper2

	def add(self, oper2 : str):
		result = int(self.regs['eax'], 2) + int(oper2, 2)
		if result > 15:
			self.cf = 1
			self.regs['eax'] = to_bin(result, 8)[4:8]
		else:
			self.cf = 0
			self.regs['eax'] = to_bin(result, 4)

	def adc(self, oper2 : str):
		result = int(self.regs['eax'], 2) + int(oper2, 2) + self.cf
		if result > 15:
			self.cf = 1
			self.regs['eax'] = to_bin(result, 8)[4:8]
		else:
			self.cf = 0
			self.regs['eax'] = to_bin(result, 4)

	def mul(self, oper2 : str):
		result = int(self.regs['eax'], 2) * int(oper2, 2)
		if result > 15:
			self.cf = 1
			bin_result = to_bin(result, 8)
			self.regs['edx'] = bin_result[0:4]
			self.regs['eax'] = bin_result[4:8]

		else:
			self.cf = 0
			bin_result = to_bin(result, 4)
			self.regs['edx'] = '0000'
			self.regs['eax'] = bin_result


	def ldc(self, oper2 : str):
		self.regs['ecx'] = oper2
	def ldb(self, oper2 : str):
		self.regs['ebx'] = oper2

	def __init__(self):
        # записываем регистры в формате словаря
		self.regs = {'eax' : '0000', 'ebx' : '0000', 'ecx' : '0000', 'edx' : '0000', 'pc' : 0}
		self.cf = 0 # флаг переполнения (CF)
		
        # создаем и заполняем память
		self.memory = [6, # длина массива памяти со значениями
					   8, 3, 4, # первый вектор
					   2, 5, 6] # второй вектор

        # генерируем команды
		for i in range(int(self.memory[0] / 2)):
            # 0:3 - команда, 4:7 - тип операнда, 8:11 - не используются, 12:15 - индекс элемента памяти
			self.memory.append('0000' + '0001' + '----' + to_bin(i + 1, 4)) # mov eax V1[i]
			self.memory.append('0001' + '0001' + '----' + to_bin(i + 1 + int(self.memory[0] / 2), 4)) # mul V2[i]
			self.memory.append('0004' + '0000' + '----' + '0010') # add eax ecx
			self.memory.append('0002' + '0000' + '----' + '0000') # ldc eax
			self.memory.append('0000' + '0000' + '----' + '0001') # mov eax ebx
			self.memory.append('0005' + '0000' + '----' + '0011') # adc eax edx
			self.memory.append('0003' + '0000' + '----' + '0000') # ldb eax
		
        # последняя команда - выход из цикла
		self.memory.append('0008------------')

	def run_one(self):
		result = True
		command = self.memory[1 + self.memory[0] + self.regs['pc']]

		if command[0:4] == '0008':
			result = False

		elif command[0:4] == '0000': # mov
			if command[4:8] == '0000':
				self.mov(self.regs[ self.reg_name(int(command[12:], 2)) ])
			elif command[4:8] == '0001':
				self.mov(to_bin(self.memory[int(command[12:], 2)], 4))

		elif command[0:4] == '0001': # mul
			if command[4:8] == '0001':
				self.mul(to_bin(self.memory[ int(command[12:], 2) ], 4))
		
		elif command[0:4] == '0002': # ldc
			if command[4:8] == '0000':
				self.ldc(self.regs[ self.reg_name(int(command[12:], 2)) ])
			elif command[4:8] == '0002':
				self.ldc(int(command[12:16], 2))

		elif command[0:4] == '0003': # ldb
			if command[4:8] == '0000':
				self.ldb(self.regs[ self.reg_name(int(command[12:], 2)) ])
			elif command[4:8] == '0002':
				self.ldb(int(command[12:16], 2))

		elif command[0:4] == '0004': # add
			if command[4:8] == '0000':
				self.add(self.regs[ self.reg_name(int(command[12:], 2)) ])

		elif command[0:4] == '0005': # adc
			if command[4:8] == '0000':
				self.adc(self.regs[ self.reg_name(int(command[12:], 2)) ])

		self.regs['pc'] = self.regs['pc'] + 1
		return result

cpu = CPU()
cpu.status_info()

while cpu.run_one():
	cpu.status_info()

print('РЕЗУЛЬТАТ = ', int(cpu.regs['ebx'] + cpu.regs['ecx'], 2))