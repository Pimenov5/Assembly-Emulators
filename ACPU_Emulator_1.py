from random import randint

def to_bin(value, length):
    result = bin(value)[2:]

    while len(result) < length:
        result = '0' + result

    return result

class CPU():
    def __init__(self):
        # записываем регистры в формате словаря
        self.regs = {'eax' : [0], 'ebx' : [0], 'ecx' : [0], 'pc' : [0]}
        # флаги тоже в формате словаря
        self.flags = {'zf' : 0}
        # создаем и заполняем память
        self.memory = list()
        for i in range(3):
            self.memory.append([randint(1, 9)])

        #генерируем команды
        self.commands = list()
        for i in range(len(self.memory)):
            #0:3 - команда, 4:7 - не используются, 8:11 - адрес регистра, 12:15 - адрес памяти
            self.commands.append('0000----' + to_bin(0, 4) + to_bin(i, 4))

        # последняя команда - выход из цикла
        self.commands.append('0001------------')

    # функции, дублирующие assembler команды
    def jmp(self, command):
        self.regs['pc'][0] = command
    def mov(self, oper1, oper2):
        oper1[0] = oper2[0]
    def add(self, oper1, oper2):
        oper1[0] = oper1[0] + oper2[0]
    def my_cmp(self, oper1, oper2):
        if oper1 < oper2:
            self.flags['zf'] = 1
        else:
            self.flags['zf'] = 0
            
    def status_info(self):
        print('CPU STATUS:')
        print(self.regs)
        print(self.memory)
        print('')

    def run_one(self):
        result = True

        command_str = self.commands[self.regs['pc'][0]]
        if command_str[0:4] == '0000' and command_str[8:12] == '0000':
            self.my_cmp(self.regs['eax'], self.memory[int(command_str[12:16], 2)])
            if self.flags['zf'] == 1:
                self.mov(self.regs['eax'], self.memory[int(command_str[12:16], 2)])

        elif command_str[0:4] == '0001':
            result = False

        self.regs['pc'][0] = self.regs['pc'][0] + 1
        return result


#код программы
cpu = CPU()
cpu.status_info()

is_run = True
while is_run:
    is_run = cpu.run_one()
    cpu.status_info()