// 商品資料
export type ProductDto = {
  id: number
  categoryId: number
  categoryName: string | null
  brand: string
  name: string
  description: string
  price: number
  stock: number
  imagePaths: string[]
}

// 商品表單
export type ProductFormState = {
  categoryId: number
  brand: string
  name: string
  description: string
  price: number
  stock: number
}

// 新增商品
export type CreateProductRequest = {
  categoryId: number
  brand: string
  name: string
  description: string
  price: number
  stock: number
  images: File[]
}
