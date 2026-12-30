**Describing the Excel-style file for the Excel Level 0 assignment:**

\- Single row on a single line

\- cells separated by one or more spaces (so space is the delimiter)

\- number of rows and cols not known

\- each row has its own number of used cells

\- number of rows from 1 to 32-bit integer (2^32)

\- Columns denoted by 'A', 'B',...'Z', 'AA', 'AB',...,'ZZ','AAA',...

\- Three **types of cell data** 

\--> Empty: represented by \[]. Must also be present in the output in same form

\--> Non-negative int.

\--> Formula: starts with '=' (use for identification)

\- cells after the last column of a row and all those after the last row are interpreted as empty (and are not part of the output)

\- All empty cells have value 0

\- Output file is a copy of the input file with only one space between cells and formulas being replaced by their results

\- Formula example: '=A1+BC2'. Infix with cell references. References may be formulas themselves

\- Input file is always compliant for now

\- O(N) memory available with N being the length of the input file.

\- Evaluating a formula more than once should be avoided



