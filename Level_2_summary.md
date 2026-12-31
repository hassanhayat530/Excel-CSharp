**Describing the Excel-style file for the Excel Level 2 assignment:**

\- Single row on a single line

\- cells separated by one or more spaces (so space is the delimiter, no spaces inside cell data)

\- number of rows and cols not known

\- each row has its own number of used cells

\- number of rows from 1 to infinity (row number guaranteed to fit in a 32-bit integer)

\- Columns denoted by 'A', 'B',...'Z', 'AA', 'AB',...,'ZZ','AAA',...

\- Four **types of cell data** 

\--> Empty: represented by \[]. Must also be present in the output in same form

\--> Non-negative int. (32-bit signed). Results of formulas can be negative

\--> Formula: starts with '=' (use for identification)

\--> Invalid: anything else (e.g. arbitrary string). Replaced by #INVVAL in the output

\- cells after the last column of a row and all those after the last row are interpreted as empty (and are not part of the output)

\- All empty cells have value 0

\- Output file is a copy of the input file with only one space between cells, formulas being replaced by their results and invalid cells/failed formulas by an error string

\- Formula example: '=A1+BC2'. Infix with one binary operator ('+', '-', '\*', '/') and two cell references (no constants). References may be formulas themselves

\- Input file is **not** always compliant anymore. Errors must be written into the cell and the program must not crash

\- Five **types of formula errors** 

\--> #ERROR: at least one operand is invalid or impossible to calculate (e.g. refers to a cell containing an error)

\--> #DIV0: division by zero

\--> #CYCLE: all cells that are part of a cycle. Cells that only depend on a cycle get #ERROR instead. No nested or tangled cycles in the input

\--> #MISSOP: operator is missing in the formula (e.g. '=error')

\--> #FORMULA: at least one operand has a syntax error (e.g. '=A1+bus'), or any formula error other than #MISSOP

\- **Extension: references to other sheets**

\--> Format is SHEET!COLUMNrow, e.g. '=Sheet1!A2+B1'. The normal format (e.g. 'A1') still works

\--> Each sheet is in a separate file named after the sheet with the .sheet extension (Sheet1!A2 is column A, row 2 in the file Sheet1.sheet)

\--> If the file of the sheet does not exist, the cell with the formula gets #ERROR (not "File Error")

\--> Every sheet can contain formulas, including references to other sheets and back to the primary sheet (the one given as the input argument)

\--> Cycles can go across sheets, so they must be detected there too

\--> Other sheets need not be evaluated completely, only the cells needed for the primary sheet. Only the primary sheet is written to the output

\- Two **types of program errors** (printed to standard output)

\--> "Argument Error": invalid number of command-line arguments (expects input and output filenames)

\--> "File Error": problem with opening or reading the files

\- O(N) memory available with N being the length of the input file.

\- Evaluating a formula more than once must be avoided (should be as fast as possible)



