from random import randint

def to_bin(value, length):
    result = bin(value)[2:]
    if len(result) > 4:
        raise

    while len(result) < length:
        result = '0' + result

    return result

class CPU():
    def __init__(self):
        self.regs = {'eax' : [0], 'ebx' : [0], 'ecx' : [0], 'pc' : [0]}
        self.flags = {'zf': 0}
        self.memory = list()
        for i in range(3):
            self.memory.append([randint(1, 9)])

    def jmp(self, command:int):
        self.regs['pc'][0] = command - 1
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
        print(self.flags)
        print(self.memory)
        print('')

    def run_one(self):
        result = True
        string = '№' + str(self.regs['pc'][0]) + ' - '
        command_str = self.memory[3 + self.regs['pc'][0]]

        # add
        if command_str[0:4] == '0000':
            string = string + 'add eax '
            if command_str[8:12] == '0000':
                self.add(self.regs['eax'], self.regs[ self.reg_name(int(command_str[12:16], 2)) ])
                string = string + self.reg_name(int(command_str[12:16], 2))
            elif command_str[8:12] == '0001':
                self.add(self.regs['eax'], self.memory[int(command_str[12:16], 2)])
                string = string + '[' + str(int(command_str[12:16], 2)) + ']'
            elif command_str[8:12] == '0010':
                self.add(self.regs['eax'], [int(command_str[12:16], 2)])
                string = string + str(int(command_str[12:16], 2))

        # mov
        if command_str[0:4] == '0010':
            string = string + 'mov eax '
            if command_str[8:12] == '0000':
                self.mov(self.regs['eax'], self.regs[ self.reg_name(int(command_str[12:16], 2)) ])
                string = string + self.reg_name(int(command_str[12:16], 2))
            elif command_str[8:12] == '0001':
                self.mov(self.regs['eax'], self.memory[int(command_str[12:16], 2)])
                string = string + '[' + str(int(command_str[12:16], 2)) + ']'
            elif command_str[8:12] == '0010':
                self.mov(self.regs['eax'], [int(command_str[12:16], 2)])
                string = string + str(int(command_str[12:16], 2))
        
        # cmp
        if command_str[0:4] == '0011':
            string = string + 'cmp eax '
            if command_str[8:12] == '0000':
                self.my_cmp(self.regs['eax'], self.regs[ self.reg_name(int(command_str[12:16], 2)) ])
                string = string + self.reg_name(int(command_str[12:16], 2))
            elif command_str[8:12] == '0001':
                self.my_cmp(self.regs['eax'], self.memory[int(command_str[12:16], 2)])
                string = string + '[' + str(int(command_str[12:16], 2)) + ']'
            elif command_str[8:12] == '0010':
                self.my_cmp(self.regs['eax'], [int(command_str[12:16], 2)])
                string = string + str(int(command_str[12:16], 2))

        # exit
        if command_str[0:4] == '0001':
            string = string + 'exit'
            result = False

        self.regs['pc'][0] = self.regs['pc'][0] + 1
        print(string)
        return result

    def reg_index(self, reg:str):
        if reg == 'eax': return '0000'
        elif reg == 'ebx': return '0001'
        elif reg == 'ecx': return '0010'

    def reg_name(self, reg:int):
        if reg == 0: return 'eax'
        elif reg == 1: return 'ebx'
        elif reg == 2: return 'ecx'

    def to_bin_command(self, command:str):
        comm_list = command.split()
        if comm_list[0] == 'add': result = '0000'
        elif comm_list[0] == 'mov': result = '0010'
        elif comm_list[0] == 'cmp': result = '0011'

        # тип первого операнда не имеет значения, т.к. команды одноадресные
        #if comm_list[1] == 'eax' or comm_list[1] == 'ebx' or comm_list[1] == 'ecx':
        result = result + '----'

        if comm_list[2] in self.regs:
            result = result + '0000' + self.reg_index(comm_list[2])
        elif comm_list[2].find('[') == 0 and comm_list[2].find(']') == len(comm_list[2]) - 1:
            result = result + '0001' + to_bin(int(comm_list[2][1:-1]), 4)
        else: result = result + '0010' + to_bin(int(comm_list[2]), 4)

        return result

    def add_command(self, command:str):
        bin_command = self.to_bin_command(command)
        self.memory.append(bin_command)

# код программы    
cpu = CPU()
cpu.status_info()

commands = []
print('Введите команды без знаков препинания:')
while True:
    command = input().strip()

    if command == 'turn off' or command == 'run': break
    elif command == 'reset': commands.clear()
    elif command == 'delete': commands.pop()
    else: commands.append(command)

if command == 'turn off': exit
elif command == 'run':
    print('')
    print(commands)

    for command in commands:
        bin_command = cpu.add_command(command)
    cpu.memory.append('0001------------')

    print('')
    print('Команды добавлены в память. Начинаю выполнение...')
    print('')
    is_run = True
    while is_run:
        is_run = cpu.run_one()
        cpu.status_info()
