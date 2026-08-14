# Token Ring CRC Simulator

A console application that simulates a Token Ring network with CRC error detection and frame retransmission.

### Features

- Simulates a Token Ring network with multiple nodes
- Transfers messages between source and destination nodes
- Controls network access using a circulating token
- Calculates and validates CRC checksums
- Simulates frame corruption on a faulty network link
- Detects corrupted data at the destination
- Retransmits failed frames automatically
- Runs each network node asynchronously
- Displays detailed transmission logs

### Technologies

- C#
- .NET 10
- Asynchronous programming
- Concurrent collections
- CRC error detection

### Running the Project

1. Clone the repository:

   `git clone https://github.com/prisege/token-ring-crc-simulator.git`

2. Open `TokenRingCrc.slnx` in Visual Studio.
3. Make sure the .NET 10 SDK is installed.
4. Press `F5` to run the simulation.