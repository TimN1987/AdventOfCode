class Day1:
    def __init__(self):
        with open("../../Data/2026/day1.txt") as f:
            self.data = f.readlines()
        self.numbers = [int(n) for n in self.data]
        self.count = [0] * 1000
        self.largest = [[0, 0]] * 3
        self.smallest = [[10**1000, 10**1000]] * 3

    def part_one(self):
        for n in self.numbers:
            self.count[n] += 1
        for i in range(1000):
            if self.count[i] > self.largest[0][1]:
                self.largest[2] = self.largest[1]
                self.largest[1] = self.largest[0]
                self.largest[0] = [i, self.count[i]]
            elif self.count[i] > self.largest[1][1]:
                self.largest[2] = self.largest[1]
                self.largest[1] = [i, self.count[i]]
            elif self.count[i] > self.largest[2][1]:
                self.largest[2] = [i, self.count[i]]
        print(f"Part one: {self.largest[0][0] * self.largest[1][0] * self.largest[2][0]}")

    def part_two(self):
        for i in range(1000):
            if self.count[i] == 0:
                continue
            if self.count[i] < self.smallest[0][1]:
                self.smallest[2] = self.smallest[1]
                self.smallest[1] = self.smallest[0]
                self.smallest[0] = [i, self.count[i]]
            elif self.count[i] < self.smallest[1][1]:
                self.smallest[2] = self.smallest[1]
                self.smallest[1] = [i, self.count[i]]
            elif self.count[i] < self.smallest[2][1]:
                self.smallest[2] = [i, self.count[i]]
        print(f"Part two: {self.smallest[0][0] * self.smallest[1][0] * self.smallest[2][0]}")
