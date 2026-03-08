export default interface IUrl {
    id: number,
    userId: number,
    userName: string,
    initial: string,
    shortened: string,
    createdAt: Date,
    deletedAt?: Date | null,
}