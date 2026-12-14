// 分類資料
export type CategoryDto = {
  id: number
  name: string
  description: string
  imagePath: string
}

// 分類表單
export type CategoryFormState = {
  name: string
  description: string
}

// 新增分類
export type CreateCategoryRequest = {
  name: string
  description: string
  image: File
}
