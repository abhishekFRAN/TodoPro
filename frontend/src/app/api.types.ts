export interface ApiError {
  code: string;
  message: string;
}

export interface ApiResponse<T> {
  status: boolean;
  message: string;
  result?: T | null;
  errors: ApiError[];
}

export interface PageResult<T> {
  items: T[];
  totalRecords: number;
  page: number;
  pageSize: number;
  totalPage: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
