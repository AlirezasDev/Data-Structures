# Data Structures (DS)

[![.NET 8](https://img.shields.io/badge/C%23-.NET%208-purple.svg)]() [![Coursework](https://img.shields.io/badge/Coursework-IUST%20DS-informational.svg)]()

Course assignments for **Data Structures** (Fall 2021, Iran University of Science and Technology, Instructor: Dr. Sauleh Eetemadi).

Course page: https://www.sauleh.ir/ds00/

## Repository Structure

| Folder | Topic | Problems |
| --- | --- | --- |
| `TestCommon/` | Shared grading processor and verification harness | `Processor`, `TestTools` |
| `A1/` | Test framework setup | `Q1Add` |
| `A2/` | Programming challenges | `Q1NaiveMaxPairWise`, `Q2FastMaxPairWise` |
| `A3/` | Algorithmic warmup | `Q1MergeSort`, `Q2FibonacciFast`, `Q3FibonacciLastDigit`, `Q4GCD`, `Q5LCM`, `Q6FibonacciMod`, `Q7FibonacciSum`, `Q8FibonacciPartialSum`, `Q9FibonacciSumSquares` |
| `A4/` | Greedy algorithms | `Q1ChangingMoney`, `Q2MaximizingLoot`, `Q3MaximizingOnlineAdRevenue`, `Q4CollectingSignatures`, `Q5MaximizeNumberOfPrizePlaces`, `Q6MaximizeSalary`, `Q7MaxSubarraySum` |
| `A5/` | Divide and conquer | `Q1BinarySearch`, `Q2MajorityElement`, `Q3ImprovingQuickSort`, `Q4NumberOfInversions`, `Q5OrganizingLottery`, `Q6ClosestPoints` |
| `A6/` | Dynamic programming 1 | `Q1MoneyChange`, `Q2PrimitiveCalculator`, `Q3EditDistance`, `Q4LCSOfTwo`, `Q5LCSOfThree` |
| `A7/` | Dynamic programming 2 | `Q1MaximumGold`, `Q2PartitioningSouvenirs`, `Q3MaximizingArithmeticExpression` |
| `A8/` | Basic data structures | `Q1CheckBrackets`, `Q2TreeHeight`, `Q3PacketProcessing` |
| `A9/` | Priority queues and disjoint sets | `Q1ConvertIntoHeap`, `Q2MergingTables`, `Q3ParallelProcessing` |
| `A10/` | Hash functions and Bloom filter | `Q1PhoneBook`, `Q2HashingWithChain`, `Q3RabinKarp`, `Q4BloomFilter` |
| `A11/` | Binary search trees and Splay trees | `Q1BinaryTreeTraversals`, `Q2IsItBST`, `Q3IsItBSTHard`, `Q4SetWithRangeSums`, `Q5Rope` |
| `A12/` | Graph algorithms 1 | `Q1MazeExit`, `Q2AddExitToMaze`, `Q3Acyclic`, `Q4OrderOfCourse`, `Q5StronglyConnected` |

## Running the Tests

1. Download the official `TestData` folders from https://www.sauleh.ir/ds00/assignments/ (excluded from git due to ~290 MB size).
2. Place `TestData/` inside each `A*/A*.Tests/` directory, or point the `DS_TESTDATA_ROOT` environment variable to a directory containing `A*.TD*` folders.
3. Run:

```bash
dotnet test Data-Structures.sln
```

## License & Contact

- **License:** See repository `LICENSE` file (if present); otherwise all rights reserved for educational/portfolio viewing.
- **Author:** [Alireza Sepehri](https://github.com/AlirezasDev) · [LinkedIn](https://www.linkedin.com/in/alsep/) · [alsep.ir](https://alsep.ir)
